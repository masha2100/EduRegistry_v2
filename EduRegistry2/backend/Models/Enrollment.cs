// Models/Enrollment.cs
namespace EduRegistry.API.Models;

public class Enrollment
{
    public int    Id           { get; set; }
    public int    StudentId    { get; set; }
    public int    CourseId     { get; set; }
    public int    CourseDateId { get; set; }  // ← було DateId
    public string Status       { get; set; } = "active";
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public Student    Student    { get; set; } = null!;
    public Course     Course     { get; set; } = null!;
    public CourseDate CourseDate { get; set; } = null!;
}