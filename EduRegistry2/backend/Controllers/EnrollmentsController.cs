// Controllers/EnrollmentsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Data;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;
using EduRegistry.API.Services;

namespace EduRegistry.API.Controllers;

[ApiController]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext         _db;
    private readonly RecommendationService _rec;
    private readonly FeedbackService       _feedback;


    public EnrollmentsController(AppDbContext db, RecommendationService rec, FeedbackService feedback)
    {
        _db  = db;
        _rec = rec;
        _feedback = feedback;
        
    }

    // GET /api/enrollments — записи поточного студента
    [HttpGet]
    public async Task<IActionResult> GetMy()
    {
        var studentId = GetStudentId();
        var enrollments = await _db.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == "active")
            .Include(e => e.Course)
            .Include(e => e.CourseDate)
            .Select(e => new EnrollmentDto(
                e.Id, e.CourseId, e.Course.Title, e.Course.Category,
                e.Course.Instructor, e.CourseDateId,
                e.CourseDate.StartDate.ToString("yyyy-MM-dd"),
                e.CourseDate.DayOfWeek, e.Status, e.EnrolledAt))
            .ToListAsync();

        return Ok(enrollments);
    }

    // GET /api/enrollments/optimal-dates/{courseId}
    // Алгоритм 2.3.5 — оптимальна дата
    [HttpGet("optimal-dates/{courseId}")]
    public async Task<IActionResult> GetOptimalDates(int courseId)
    {
        var studentId = GetStudentId();
        var result    = await _rec.GetOptimalDatesAsync(courseId, studentId);

        return Ok(result.Select(x => new
        {
            date = new CourseDateDto(
                x.Date.Id, x.Date.CourseId,
                x.Date.StartDate.ToString("yyyy-MM-dd"),
                x.Date.DayOfWeek, x.Date.AvailableSeats),
            score       = x.Score,
            isOptimal   = true
        }));
    }

    // POST /api/enrollments
    // Алгоритм 2.3.2 — транзакція Serializable, перевірка місць
    [HttpPost]
    public async Task<IActionResult> Enroll(EnrollDto dto)
    {
        var studentId = GetStudentId();

        // Перевірка унікальності — чи вже записаний
        if (await _db.Enrollments.AnyAsync(e =>
                e.StudentId == studentId &&
                e.CourseId  == dto.CourseId &&
                e.Status    == "active"))
            return BadRequest(new { error = "Ви вже записані на цей курс." });

        // BEGIN TRANSACTION з рівнем ізоляції Serializable
        // для запобігання race condition
        await using var tx = await _db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            // SELECT AvailableSeats FOR UPDATE
            var date = await _db.CourseDates
                .FirstOrDefaultAsync(d => d.Id == dto.DateId && d.IsActive);

            if (date is null)
                return NotFound(new { error = "Дату не знайдено." });

            // IF AvailableSeats > 0
            if (date.AvailableSeats <= 0)
            {
                await tx.RollbackAsync();
                return BadRequest(new { error = "Немає вільних місць на обрану дату." });
            }

            var course = await _db.Courses.FindAsync(dto.CourseId);
            if (course is null) return NotFound();

            // UPDATE CourseDates SET AvailableSeats = AvailableSeats - 1
            date.AvailableSeats--;

            // UPDATE Courses SET CurrentStudents = CurrentStudents + 1
            course.CurrentStudents++;

            // INSERT INTO Enrollments
            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId  = dto.CourseId,
                CourseDateId = dto.DateId,
                Status    = "active"
            };
            _db.Enrollments.Add(enrollment);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            // Positive feedback — записався на рекомендований курс
            await _feedback.PositiveFeedbackAsync(studentId, dto.CourseId);
            // Оновити рекомендації після запису
            await _rec.BuildAsync(studentId);

            return Ok(new
            {
                message    = $"Ви успішно записались на «{course.Title}».",
                enrollmentId = enrollment.Id
            });
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            return StatusCode(500, new { error = "Помилка запису. Спробуйте ще раз." });
        }
    }

    // DELETE /api/enrollments/{id} — скасувати запис
    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var studentId  = GetStudentId();
        var enrollment = await _db.Enrollments
            .Include(e => e.CourseDate)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id && e.StudentId == studentId);

        if (enrollment is null) return NotFound();

        // Повернути місце
        enrollment.Status                = "cancelled";
        enrollment.CourseDate.AvailableSeats++;
        enrollment.Course.CurrentStudents =
            Math.Max(0, enrollment.Course.CurrentStudents - 1);

        await _db.SaveChangesAsync();
        return Ok(new { message = "Запис скасовано." });
    }

   
    // GET /api/enrollments/all  [admin]
    [HttpGet("all")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await _db.Enrollments
            .Where(e => e.Status == "active")
            .Include(e => e.Course)
            .Include(e => e.Student)
            .Select(e => new {
                e.Id,
                e.StudentId,
                studentName = $"{e.Student.FirstName} {e.Student.LastName}",
                courseTitle = e.Course.Title,
                e.Status
            })
            .ToListAsync();

        return Ok(enrollments);
    }

    // PUT /api/enrollments/{id}/complete  [admin]
    [HttpPut("{id}/complete")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Complete(int id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();

        enrollment.Status = "completed";
        await _db.SaveChangesAsync();

        return Ok(new { message = "Курс позначено як завершений." });
    }

    private int GetStudentId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}