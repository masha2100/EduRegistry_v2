// Controllers/CoursesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;
using EduRegistry.API.Services;
using System.Security.Claims;

namespace EduRegistry.API.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EmailService _email;

    public CoursesController(AppDbContext db, EmailService email)
    {
        _db    = db;
        _email = email;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? category,
        [FromQuery] double? minRating,
        [FromQuery] string? startDate,
        [FromQuery] string? sort)
    {
        var query = _db.Courses
            .Include(c => c.Reviews)
            .Include(c => c.CourseDates)
            .Where(c => c.IsActive)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(c => c.Category == category);

        if (minRating.HasValue)
            query = query.Where(c => c.AverageRating >= minRating.Value);

        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var date))
            query = query.Where(c => c.CourseDates.Any(d => d.StartDate >= date && d.IsActive));

        var courses = await query.ToListAsync();

        var result = sort switch
        {
            "seats"   => courses.OrderByDescending(c => c.MaxStudents - c.CurrentStudents),
            "credits" => courses.OrderByDescending(c => c.Credits),
            "newest"  => courses.OrderByDescending(c => c.CreatedAt),
            _         => courses.OrderByDescending(c => c.AverageRating)
        };

        return Ok(result.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Courses
            .Include(c => c.Reviews)
            .Include(c => c.CourseDates)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (c is null) return NotFound();
        return Ok(ToDto(c));
    }

    [HttpGet("{id}/dates")]
    public async Task<IActionResult> GetDates(int id)
    {
        var dates = await _db.CourseDates
            .Where(d => d.CourseId == id && d.IsActive && d.AvailableSeats > 0)
            .OrderBy(d => d.StartDate)
            .Select(d => new CourseDateDto(
                d.Id, d.CourseId,
                d.StartDate.ToString("yyyy-MM-dd"),
                d.DayOfWeek, d.AvailableSeats))
            .ToListAsync();

        return Ok(dates);
    }

    // POST /api/courses — тільки викладач
    [HttpPost]
    [Authorize(Roles = "teacher")]
    public async Task<IActionResult> Create(CreateCourseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) ||
            string.IsNullOrWhiteSpace(dto.Instructor))
            return BadRequest(new { error = "Назва та викладач обов'язкові." });

        if (dto.MaxStudents < 1)
            return BadRequest(new { error = "Кількість місць має бути більше 0." });

        var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var teacher   = await _db.Students.FindAsync(teacherId);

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
            CreatedByAdminId = teacherId
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        var emails = await _db.UserPreferences
            .Where(p => p.NotificationsEnabled)
            .Join(_db.Students, p => p.StudentId, s => s.Id, (p, s) => s.Email)
            .ToListAsync();

        _ = _email.SendNewCourseAsync(emails, course.Title, course.Category, course.Instructor);

        return Ok(ToDto(course));
    }

    // POST /api/courses/dates — тільки викладач
    [HttpPost("dates")]
    [Authorize(Roles = "teacher")]
    public async Task<IActionResult> AddDate(CreateCourseDateDto dto)
    {
        var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var course    = await _db.Courses.FindAsync(dto.CourseId);

        if (course is null) return NotFound();

        // Перевірка — тільки свій курс
        if (course.CreatedByAdminId != teacherId)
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

    // DELETE /api/courses/{id} — тільки свій курс
    [HttpDelete("{id}")]
    [Authorize(Roles = "teacher")]
    public async Task<IActionResult> Delete(int id)
    {
        var teacherId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var course    = await _db.Courses.FindAsync(id);

        if (course is null) return NotFound();

        if (course.CreatedByAdminId != teacherId)
            return Forbid();

        course.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static CourseDto ToDto(Course c) => new(
        c.Id, c.Title, c.Category, c.Instructor,
        c.Description, c.WhatYouLearn,
        c.MaxStudents, c.CurrentStudents,
        c.Credits,
        Math.Round(c.AverageRating, 1),
        c.Reviews.Count, c.IsActive);
}