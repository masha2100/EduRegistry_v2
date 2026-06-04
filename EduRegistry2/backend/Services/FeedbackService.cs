using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using EduRegistry.API.Data;
using EduRegistry.API.Models;

namespace EduRegistry.API.Services;

public class FeedbackService
{
    private readonly AppDbContext _db;
    private const double MIN  = 0.05;
    private const double MAX  = 0.40;
    private const double STEP = 0.01;

    public FeedbackService(AppDbContext db) => _db = db;

    // Викликається коли студент записався на рекомендований курс
    public async Task PositiveFeedbackAsync(int studentId, int courseId)
    {
        var weights = await GetOrCreateAsync(studentId);
        var rec     = await _db.Recommendations
            .FirstOrDefaultAsync(r =>
                r.StudentId == studentId && r.CourseId == courseId);

        if (rec is null) return;

        var course = await _db.Courses.FindAsync(courseId);
        if (course is null) return;

        var prefs    = await _db.UserPreferences
            .FirstOrDefaultAsync(p => p.StudentId == studentId);
        var prefCats = Des(prefs?.PreferredCategories);
        var quizDoms = Des(prefs?.QuizDomains);

        if (course.AverageRating >= 4.5)
            weights.WeightRating = Clamp(weights.WeightRating + STEP);

        if (prefCats.Contains(course.Category))
            weights.WeightCategory = Clamp(weights.WeightCategory + STEP);

        if (quizDoms.Contains(course.Category))
            weights.WeightDomain = Clamp(weights.WeightDomain + STEP);

        if (CareerMatch(prefs?.QuizCareer, course.Category))
            weights.WeightCareer = Clamp(weights.WeightCareer + STEP);

        weights.TotalEnrollments++;
        weights.UpdatedAt = DateTime.UtcNow;

        NormalizeBase(weights);
        await _db.SaveChangesAsync();
    }

    public async Task<StudentWeights> GetOrCreateAsync(int studentId)
    {
        var w = await _db.StudentWeights
            .FirstOrDefaultAsync(x => x.StudentId == studentId);
        if (w is not null) return w;

        w = new StudentWeights { StudentId = studentId };
        _db.StudentWeights.Add(w);
        await _db.SaveChangesAsync();
        return w;
    }

    private static void NormalizeBase(StudentWeights w)
    {
        double sum = w.WeightRating + w.WeightPopularity + w.WeightCategory;
        if (sum == 0) return;
        double f = 0.50 / sum;
        w.WeightRating     = Math.Round(w.WeightRating     * f, 4);
        w.WeightPopularity = Math.Round(w.WeightPopularity * f, 4);
        w.WeightCategory   = Math.Round(w.WeightCategory   * f, 4);
    }

    private static double Clamp(double v) =>
        Math.Round(Math.Max(MIN, Math.Min(MAX, v)), 4);

    private static bool CareerMatch(string? career, string cat) =>
        (career, cat) switch
        {
            ("frontend","programming") or ("data_scientist","data") or
            ("data_scientist","math")  or ("designer","design") or
            ("security_eng","security") or ("security_eng","networks") => true,
            _ => false
        };

    private static List<string> Des(string? j) =>
        j is not null
            ? JsonSerializer.Deserialize<List<string>>(j) ?? []
            : [];
}

