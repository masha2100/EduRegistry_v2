// Controllers/ReviewsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;

namespace EduRegistry.API.Controllers;

[ApiController][Route("api/reviews")][Authorize]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReviewsController(AppDbContext db) => _db = db;

    [HttpGet][AllowAnonymous]
    public async Task<IActionResult> GetByCourse([FromQuery] int courseId)
    {
        var reviews = await _db.Reviews
            .Where(r => r.CourseId == courseId).Include(r => r.Student)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
        if (!reviews.Any())
            return Ok(new CourseReviewSummaryDto(0,0,0,0,0,0,0,[]));
        var avg  = Math.Round(reviews.Average(r => r.Stars), 1);
        var list = reviews.Select(r => new ReviewDto(r.Id, r.StudentId,
            $"{r.Student.FirstName} {r.Student.LastName}",
            r.Stars, r.Comment, r.CreatedAt)).ToList();
        return Ok(new CourseReviewSummaryDto(avg, reviews.Count,
            reviews.Count(r=>r.Stars==5), reviews.Count(r=>r.Stars==4),
            reviews.Count(r=>r.Stars==3), reviews.Count(r=>r.Stars==2),
            reviews.Count(r=>r.Stars==1), list));
    }

    [HttpGet("all")][Authorize(Roles="teacher")]
    public async Task<IActionResult> GetAll()
    {
        var reviews = await _db.Reviews
            .Include(r=>r.Student).Include(r=>r.Course)
            .OrderByDescending(r=>r.CreatedAt)
            .Select(r => new {
                r.Id,
                studentName=$"{r.Student.FirstName} {r.Student.LastName}",
                courseTitle=r.Course.Title, r.Stars, r.Comment, r.CreatedAt
            }).ToListAsync();
        return Ok(reviews);
    }

    [HttpPost]
    public async Task<IActionResult> Upsert(UpsertReviewDto dto)
    {
        if (dto.Stars < 1 || dto.Stars > 5)
            return BadRequest(new { error = "Оцінка має бути від 1 до 5." });
        var sid = GetId();
        var enrolled = await _db.Enrollments.AnyAsync(e =>
            e.StudentId==sid && e.CourseId==dto.CourseId && e.Status=="active");
        if (!enrolled) return Forbid();
        var ex = await _db.Reviews.FirstOrDefaultAsync(r =>
            r.StudentId==sid && r.CourseId==dto.CourseId);
        if (ex is not null) { ex.Stars=dto.Stars; ex.Comment=dto.Comment; ex.CreatedAt=DateTime.UtcNow; }
        else _db.Reviews.Add(new Review { StudentId=sid, CourseId=dto.CourseId, Stars=dto.Stars, Comment=dto.Comment });
        await _db.SaveChangesAsync();
        await RecalcRating(dto.CourseId);
        return Ok(new { message = "Відгук збережено." });
    }

    [HttpDelete("{courseId}")]
    public async Task<IActionResult> Delete(int courseId)
    {
        var sid = GetId();
        var rev = await _db.Reviews.FirstOrDefaultAsync(r => r.StudentId==sid && r.CourseId==courseId);
        if (rev is null) return NotFound();
        _db.Reviews.Remove(rev);
        await _db.SaveChangesAsync();
        await RecalcRating(courseId);
        return NoContent();
    }

    private async Task RecalcRating(int cid)
    {
        var all = await _db.Reviews.Where(r=>r.CourseId==cid).ToListAsync();
        var c   = await _db.Courses.FindAsync(cid);
        if (c is null) return;
        c.AverageRating = all.Any() ? Math.Round(all.Average(r=>r.Stars),1) : 0;
        await _db.SaveChangesAsync();
    }
    private int GetId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}

// ─────────────────────────────────────────────────────────────────
[ApiController]
[Route("api/recommendations")]
[Authorize(Roles = "student")]
public class RecommendationsController : ControllerBase
{
    private readonly Services.RecommendationService _rec;

    public RecommendationsController(Services.RecommendationService rec) => _rec = rec;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var sid  = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var list = await _rec.BuildAsync(sid);

        return Ok(list.Select(x => new RecommendationDto(
            x.rec.CourseId,
            x.rec.Course.Title,
            x.rec.Course.Category,
            x.rec.Course.Instructor,
            x.rec.Course.Description,
            x.rec.Course.WhatYouLearn,
            x.rec.Course.AverageRating,
            x.rec.Course.Reviews.Count,
            x.rec.Course.MaxStudents - x.rec.Course.CurrentStudents,
            x.breakdown.TotalPct,
            x.rec.Reason,
            x.signals,
            x.breakdown)));
    }
}

// ─────────────────────────────────────────────────────────────────
[ApiController][Route("api/preferences")]
[Authorize(Roles="student")]
public class PreferencesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly Services.RecommendationService _rec;
    public PreferencesController(AppDbContext db, Services.RecommendationService rec)
    { _db=db; _rec=rec; }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var sid   = GetId();
        var prefs = await _db.UserPreferences.FirstOrDefaultAsync(p=>p.StudentId==sid);
        if (prefs is null) return Ok(new PreferencesDto([],[],true,false,null,null,null));
        return Ok(new PreferencesDto(
            Des(prefs.PreferredCategories), Des(prefs.PreferredDays),
            prefs.NotificationsEnabled, prefs.QuizCompleted,
            prefs.QuizGoal, prefs.QuizLevel, prefs.QuizCareer));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdatePreferencesDto dto)
    {
        var prefs = await GetOrCreate(GetId());
        prefs.PreferredCategories  = Ser(dto.PreferredCategories);
        prefs.PreferredDays        = Ser(dto.PreferredDays);
        prefs.NotificationsEnabled = dto.NotificationsEnabled;
        prefs.UpdatedAt            = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Збережено." });
    }

    [HttpPost("quiz")]
public async Task<IActionResult> SaveQuiz(SaveQuizDto dto)
{
    var sid   = GetId();
    var prefs = await GetOrCreate(sid);

    prefs.QuizGoal=dto.Goal; prefs.QuizLevel=dto.Level;
    prefs.QuizTime=dto.Time; prefs.QuizStyle=dto.Style;
    prefs.QuizDomains=Ser(dto.Domains); prefs.QuizCareer=dto.Career;
    prefs.QuizBlocker=dto.Blocker; prefs.QuizCompleted=true;
    prefs.PreferredCategories=Ser(dto.Domains);
    prefs.UpdatedAt=DateTime.UtcNow;

    await _db.SaveChangesAsync();

    var recs = await _rec.BuildAsync(sid);

    return Ok(new {
        message = "Квіз збережено!",
        recommendations = recs.Select(x => new RecommendationDto(
            x.rec.CourseId, x.rec.Course.Title, x.rec.Course.Category,
            x.rec.Course.Instructor, x.rec.Course.Description,
            x.rec.Course.WhatYouLearn, x.rec.Course.AverageRating,
            x.rec.Course.Reviews.Count,
            x.rec.Course.MaxStudents - x.rec.Course.CurrentStudents,
            x.breakdown.TotalPct, x.rec.Reason, x.signals, x.breakdown))
    });
}

    [HttpDelete("quiz")]
    public async Task<IActionResult> ResetQuiz()
    {
        var prefs = await _db.UserPreferences.FirstOrDefaultAsync(p=>p.StudentId==GetId());
        if (prefs is null) return NotFound();
        prefs.QuizGoal=prefs.QuizLevel=prefs.QuizTime=prefs.QuizStyle=
        prefs.QuizDomains=prefs.QuizCareer=prefs.QuizBlocker=null;
        prefs.QuizCompleted=false; prefs.UpdatedAt=DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { message="Квіз скинуто." });
    }

    private async Task<UserPreferences> GetOrCreate(int sid)
    {
        var p = await _db.UserPreferences.FirstOrDefaultAsync(x=>x.StudentId==sid);
        if (p is not null) return p;
        p = new UserPreferences { StudentId=sid };
        _db.UserPreferences.Add(p);
        await _db.SaveChangesAsync();
        return p;
    }
    private static List<string> Des(string? j) =>
        j is not null ? JsonSerializer.Deserialize<List<string>>(j)??[] : [];
    private static string Ser(List<string> l) => JsonSerializer.Serialize(l);
    private int GetId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
