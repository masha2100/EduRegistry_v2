using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;

namespace EduRegistry.API.Services;

public class RecommendationService
{
    private readonly AppDbContext       _db;
    private readonly SentimentService   _sentiment;
    private readonly FeedbackService    _feedback;
    private readonly ReviewSignalService _signal;

    public RecommendationService(
        AppDbContext db,
        SentimentService sentiment,
        FeedbackService feedback,
        ReviewSignalService signal)
    {
        _db        = db;
        _sentiment = sentiment;
        _feedback  = feedback;
        _signal    = signal;
    }

    public async Task<List<(Recommendation rec, ScoreBreakdownDto breakdown, List<string> signals)>>
        BuildAsync(int studentId)
    {
        var prefs       = await _db.UserPreferences.FirstOrDefaultAsync(p => p.StudentId == studentId);
        var prefCats    = Des(prefs?.PreferredCategories);
        var quizDomains = Des(prefs?.QuizDomains);
        var quizCareer  = prefs?.QuizCareer;
        var quizLevel   = prefs?.QuizLevel;
        var quizTime    = prefs?.QuizTime;
        var quizStyle   = prefs?.QuizStyle;
        var quizBlocker = prefs?.QuizBlocker;
        var quizGoal    = prefs?.QuizGoal;
        var quizDone    = prefs?.QuizCompleted ?? false;

        // Персональні ваги студента (динамічні)
        var weights = await _feedback.GetOrCreateAsync(studentId);

        var enrolledIds = await _db.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == "active")
            .Select(e => e.CourseId).ToListAsync();

        var courses = await _db.Courses
            .Include(c => c.Reviews)
            .Where(c => c.IsActive
                     && !enrolledIds.Contains(c.Id)
                     && c.CurrentStudents < c.MaxStudents)
            .ToListAsync();

        var allRatings = courses.SelectMany(c => c.Reviews).ToList();
        double globalAvg = allRatings.Any()
            ? allRatings.Average(r => r.Stars) : 4.0;

        var results = courses.Select(c =>
        {
            var reviews  = c.Reviews.ToList();
            var comments = reviews.Select(r => r.Comment);

            // ── Блок 1: Відгуки (макс 35%) ───────────────────────
            var signals       = _signal.AnalyzeCourse(comments);
            var topSignals    = _signal.TopSignals(signals);
            double matchScore = 0;

            if (quizDone && reviews.Count >= 3)
                matchScore = _signal.MatchScore(signals, quizStyle, quizBlocker, quizGoal);

            int reviewPct = CalcReviewScore(c, reviews, globalAvg, matchScore);
            int signalPct = (int)Math.Round(matchScore * 15);

            // ── Блок 2: Популярність (динамічна вага) ────────────
            double fillRate    = c.MaxStudents > 0
                ? (double)c.CurrentStudents / c.MaxStudents : 0;
            int popularityPct  = (int)Math.Round(fillRate * weights.WeightPopularity * 100);

            // ── Блок 3: Категорія (динамічна вага) ───────────────
            int categoryPct = prefCats.Contains(c.Category)
                ? (int)Math.Round(weights.WeightCategory * 100) : 0;

            // ── Блок 4: Quiz бонуси (динамічні ваги) ─────────────
            int domainPct = 0, careerPct = 0, levelPct = 0;

            string reason = reviewPct >= 25 && topSignals.Any()
                ? $"Студенти пишуть: {topSignals.First()}"
                : categoryPct > 0
                    ? "Відповідає вашим уподобанням"
                    : "Популярний курс";

            if (quizDone)
            {
                int hits = quizDomains.Count(d => DomainMatch(d, c.Category));
                domainPct = Math.Min(
                    (int)Math.Round(weights.WeightDomain * 100),
                    hits * (int)Math.Round(weights.WeightDomain * 50));

                if (CareerMatch(quizCareer, c.Category))
                {
                    careerPct = (int)Math.Round(weights.WeightCareer * 100);
                    reason    = "Відповідає вашому кар'єрному треку";
                }

                levelPct = LevelMatch(quizLevel, c)
                    ? (int)Math.Round(weights.WeightLevel * 100) : 0;

                if (topSignals.Any() && matchScore >= 0.4)
                    reason = $"Студенти пишуть: {string.Join(", ", topSignals)}";
            }

            int total = Math.Min(99, Math.Max(1,
                reviewPct + popularityPct + categoryPct +
                domainPct + careerPct + levelPct));

            var breakdown = new ScoreBreakdownDto(
                reviewPct, popularityPct, categoryPct,
                careerPct, domainPct, levelPct,
                signalPct, total);

            return (
                new Recommendation
                {
                    StudentId = studentId,
                    CourseId  = c.Id,
                    Score     = total / 100.0,
                    Reason    = reason,
                    Course    = c
                },
                breakdown,
                topSignals
            );
        })
        .OrderByDescending(x => x.breakdown.TotalPct)
        .Take(8)
        .ToList();

        _db.Recommendations.RemoveRange(
            _db.Recommendations.Where(r => r.StudentId == studentId));
        _db.Recommendations.AddRange(results.Select(x => new Recommendation
        {
            StudentId = x.Item1.StudentId,
            CourseId  = x.Item1.CourseId,
            Score     = x.Item1.Score,
            Reason    = x.Item1.Reason
        }));
        await _db.SaveChangesAsync();

        return results;
    }

    private int CalcReviewScore(
        Course course, List<Review> reviews,
        double globalAvg, double matchScore)
    {
        if (!reviews.Any())
        {
            double fill = course.MaxStudents > 0
                ? (double)course.CurrentStudents / course.MaxStudents : 0;
            return fill >= 0.5 ? 14 : 10;
        }

        if (reviews.Count < 3)
        {
            double C  = 5.0;
            double b  = (reviews.Count * course.AverageRating + C * globalAvg)
                      / (reviews.Count + C);
            double t  = reviews.Count / 20.0;
            return (int)Math.Round(((b / 5.0 * 0.85) + (t * 0.15)) * 25);
        }

        double C2 = 5.0;
        double b2 = (reviews.Count * course.AverageRating + C2 * globalAvg)
                  / (reviews.Count + C2);

        var comments   = reviews.Select(r => r.Comment);
        double sent    = _sentiment.Analyze(comments);
        double trust   = Math.Min(1.0, reviews.Count / 20.0);

        double base_   = (b2 / 5.0 * 0.70) + (sent * 0.15) + (trust * 0.15);
        double final_  = base_ + (matchScore * 0.20);

        return (int)Math.Round(Math.Min(1.0, Math.Max(0, final_)) * 35);
    }

    public async Task<List<CourseDateScore>> GetOptimalDatesAsync(int courseId, int studentId)
    {
        var prefs    = await _db.UserPreferences.FirstOrDefaultAsync(p => p.StudentId == studentId);
        var prefDays = Des(prefs?.PreferredDays);
        var dates    = await _db.CourseDates
            .Where(d => d.CourseId == courseId && d.IsActive && d.AvailableSeats > 0)
            .ToListAsync();
        var result   = new List<CourseDateScore>();
        foreach (var d in dates)
        {
            double score = d.AvailableSeats * 0.5;
            if (prefDays.Contains(d.DayOfWeek)) score += 30;
            var conflicts = await _db.Enrollments.CountAsync(e =>
                e.StudentId == studentId && e.Status == "active" &&
                e.CourseDate.StartDate.Date == d.StartDate.Date);
            score -= conflicts * 10;
            result.Add(new CourseDateScore(d, Math.Round(score, 2)));
        }
        return result.OrderByDescending(x => x.Score).Take(3).ToList();
    }

    private static bool DomainMatch(string d, string cat) =>
        (d, cat) switch
        {
            ("programming","programming") or ("data","data") or
            ("design","design") or ("security","security") or
            ("math","math") or ("networks","networks") or
            ("data","math") or ("security","networks") => true,
            _ => false
        };

    private static bool CareerMatch(string? career, string cat) =>
        (career, cat) switch
        {
            ("frontend","programming") or ("data_scientist","data") or
            ("data_scientist","math")  or ("designer","design") or
            ("security_eng","security") or ("security_eng","networks") => true,
            _ => false
        };

    private static bool LevelMatch(string? level, Course c) =>
        level switch
        {
            "beginner"     => c.Credits <= 3,
            "elementary"   => c.Credits <= 4,
            "intermediate" => c.Credits >= 3,
            "advanced"     => c.Credits >= 4 && c.AverageRating >= 4.0,
            _              => true
        };

    private static List<string> Des(string? j) =>
        j is not null ? JsonSerializer.Deserialize<List<string>>(j) ?? [] : [];
}

public record CourseDateScore(CourseDate Date, double Score);