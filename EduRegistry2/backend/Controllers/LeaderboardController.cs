using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduRegistry.API.Data;

namespace EduRegistry.API.Controllers;
// Controllers/LeaderboardController.cs
[ApiController]
[Route("api/leaderboard")]
[Authorize]
public class LeaderboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public LeaderboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var students = await _db.Students
            .Where(s => s.Role == "student")
            .Select(s => new {
                s.Id,
                fullName = $"{s.FirstName} {s.LastName}",
                completedCourses = _db.Enrollments
                    .Count(e => e.StudentId == s.Id && e.Status == "completed")
            })
            .OrderByDescending(s => s.completedCourses)
            .ToListAsync();

        return Ok(students);
    }
}