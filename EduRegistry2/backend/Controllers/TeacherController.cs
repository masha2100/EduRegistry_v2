using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;

namespace EduRegistry.API.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = "teacher")]
public class TeacherController : ControllerBase
{
    private readonly AppDbContext _db;
    public TeacherController(AppDbContext db) => _db = db;

    // GET /api/teacher/courses
    [HttpGet("courses")]
    public async Task<IActionResult> MyCourses()
    {
        var tid = GetId();
        var courses = await _db.Courses
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .Include(c => c.CourseDates)
            .Where(c => c.CreatedByAdminId == tid && c.IsActive)
            .ToListAsync();

        return Ok(courses.Select(c => new
        {
            c.Id, c.Title, c.Category, c.Instructor,
            c.Description, c.MaxStudents, c.CurrentStudents,
            c.Credits, c.AverageRating,
            ReviewCount     = c.Reviews.Count,
            EnrollmentCount = c.Enrollments.Count(e => e.Status == "active"),
            Dates = c.CourseDates.Select(d => new CourseDateDto(
                d.Id, d.CourseId,
                d.StartDate.ToString("yyyy-MM-dd"),
                d.DayOfWeek, d.AvailableSeats))
        }));
    }

    // GET /api/teacher/stats
    [HttpGet("stats")]
    public async Task<IActionResult> Stats()
    {
        var tid = GetId();
        var courses = await _db.Courses
            .Where(c => c.CreatedByAdminId == tid && c.IsActive)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .ToListAsync();

        var totalStudents = courses.Sum(c => c.Enrollments.Count(e => e.Status == "active"));
        var totalReviews  = courses.Sum(c => c.Reviews.Count);
        var allStars      = courses.SelectMany(c => c.Reviews).ToList();
        var avgRating     = allStars.Any()
            ? Math.Round(allStars.Average(r => r.Stars), 1) : 0;

        return Ok(new
        {
            totalCourses  = courses.Count,
            totalStudents,
            totalReviews,
            avgRating
        });
    }

    // POST /api/teacher/courses
[HttpPost("courses")]
public async Task<IActionResult> CreateCourse(CreateCourseDto dto)
{
    if (string.IsNullOrWhiteSpace(dto.Title) || dto.MaxStudents < 1)
        return BadRequest(new { error = "Заповніть назву та кількість місць." });

    var tid     = GetId();
    var teacher = await _db.Students.FindAsync(tid);

    var course = new Course
    {
        Title            = dto.Title,
        Category         = dto.Category,
        Instructor       = !string.IsNullOrEmpty(dto.Instructor)
            ? dto.Instructor
            : $"{teacher?.FirstName} {teacher?.LastName}",
        Description      = dto.Description,
        WhatYouLearn     = dto.WhatYouLearn ?? "",
        MaxStudents      = dto.MaxStudents,
        Credits          = dto.Credits,
        CreatedByAdminId = tid
    };

    _db.Courses.Add(course);
    await _db.SaveChangesAsync();

    return Ok(new { course.Id, course.Title, message = "Курс створено." });
}

// POST /api/teacher/courses/dates
[HttpPost("courses/dates")]
public async Task<IActionResult> AddDate(CreateCourseDateDto dto)
{
    var tid    = GetId();
    var course = await _db.Courses.FindAsync(dto.CourseId);

    if (course is null || course.CreatedByAdminId != tid)
        return Forbid();

    if (!DateTime.TryParse(dto.StartDate, out var parsedDate))
        return BadRequest(new { error = "Невірний формат дати." });

    var cd = new CourseDate
    {
        CourseId       = dto.CourseId,
        StartDate      = parsedDate,
        DayOfWeek      = dto.DayOfWeek,
        AvailableSeats = dto.AvailableSeats
    };

    _db.CourseDates.Add(cd);
    await _db.SaveChangesAsync();

    return Ok(new CourseDateDto(cd.Id, cd.CourseId,
        cd.StartDate.ToString("yyyy-MM-dd"),
        cd.DayOfWeek, cd.AvailableSeats));
}

// DELETE /api/teacher/courses/{id}
[HttpDelete("courses/{courseId}")]
public async Task<IActionResult> DeleteCourse(int courseId)
{
    var tid    = GetId();
    var course = await _db.Courses.FindAsync(courseId);

    if (course is null || course.CreatedByAdminId != tid)
        return Forbid();

    course.IsActive = false;
    await _db.SaveChangesAsync();
    return Ok(new { message = "Курс видалено." });
}

    // GET /api/teacher/courses/{courseId}/students
    [HttpGet("courses/{courseId}/students")]
    public async Task<IActionResult> Students(int courseId)
    {
        var tid    = GetId();
        var course = await _db.Courses.FindAsync(courseId);
        if (course is null || course.CreatedByAdminId != tid) return Forbid();

        var students = await _db.Enrollments
            .Where(e => e.CourseId == courseId && e.Status == "active")
            .Include(e => e.Student)
            .Include(e => e.CourseDate)
            .Select(e => new
            {
                enrollmentId = e.Id,
                studentId    = e.Student.Id,
                fullName     = $"{e.Student.FirstName} {e.Student.LastName}",
                e.Student.Email,
                startDate    = e.CourseDate.StartDate.ToString("yyyy-MM-dd"),
                dayOfWeek    = e.CourseDate.DayOfWeek,
                e.Status,
                hasReview    = _db.Reviews.Any(r =>
                    r.StudentId == e.StudentId && r.CourseId == courseId),
                reviewStars  = _db.Reviews
                    .Where(r => r.StudentId == e.StudentId && r.CourseId == courseId)
                    .Select(r => (int?)r.Stars).FirstOrDefault()
            })
            .ToListAsync();

        return Ok(students);
    }

    // DELETE /api/teacher/enrollments/{id}
    [HttpDelete("enrollments/{enrollmentId}")]
    public async Task<IActionResult> RemoveStudent(int enrollmentId)
    {
        var tid        = GetId();
        var enrollment = await _db.Enrollments
            .Include(e => e.Course)
            .Include(e => e.CourseDate)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId);

        if (enrollment is null) return NotFound();
        if (enrollment.Course.CreatedByAdminId != tid) return Forbid();

        enrollment.Status = "cancelled";
        enrollment.CourseDate.AvailableSeats++;
        enrollment.Course.CurrentStudents =
            Math.Max(0, enrollment.Course.CurrentStudents - 1);

        await _db.SaveChangesAsync();
        return Ok(new { message = "Студента відраховано." });
    }

    private int GetId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}