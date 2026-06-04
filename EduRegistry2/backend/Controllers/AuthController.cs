// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduRegistry.API.Data;
using EduRegistry.API.DTOs;
using EduRegistry.API.Models;
using EduRegistry.API.Services;

namespace EduRegistry.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService   _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db  = db;
        _jwt = jwt;
    }

    // POST /api/auth/register
    // Обидві ролі — студент і адміністратор — реєструються тут
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.Email)     ||
            string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { error = "Заповніть усі обов'язкові поля." });

        if (dto.Password.Length < 6)
            return BadRequest(new { error = "Пароль має бути мінімум 6 символів." });

        // Алгоритм 2.3.1 — перевірка унікальності email → HTTP 409
        if (await _db.Students.AnyAsync(s => s.Email == dto.Email.ToLower().Trim()))
            return Conflict(new { error = "Email вже використовується." });

       
var role = dto.Role == "teacher" ? "teacher" : "student";

        var student = new Student
        {
            FirstName    = dto.FirstName.Trim(),
            LastName     = dto.LastName.Trim(),
            Email        = dto.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role         = role
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        // Створити порожні уподобання для нового студента
        if (role == "student")
        {
            _db.UserPreferences.Add(new UserPreferences
            {
                StudentId = student.Id,
                PreferredCategories = "[]",
                PreferredDays       = "[]"
            });
            await _db.SaveChangesAsync();
        }

        var token = _jwt.Generate(student);
        return Ok(new AuthResponseDto(
            student.Id, $"{student.FirstName} {student.LastName}",
            student.Email, student.Role, token));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.Email == dto.Email.ToLower().Trim());

        if (student is null || !BCrypt.Net.BCrypt.Verify(dto.Password, student.PasswordHash))
            return Unauthorized(new { error = "Невірний email або пароль." });

        var token = _jwt.Generate(student);
        return Ok(new AuthResponseDto(
            student.Id, $"{student.FirstName} {student.LastName}",
            student.Email, student.Role, token));
    }
}
