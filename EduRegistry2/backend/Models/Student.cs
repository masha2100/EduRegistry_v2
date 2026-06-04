// Models/Student.cs
namespace EduRegistry.API.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName  { get; set; } = "";
    public string Email     { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    // "student" | "admin" — обидві ролі реєструються
    public string Role      { get; set; } = "student";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Enrollment>      Enrollments     { get; set; } = [];
    public List<Review>          Reviews         { get; set; } = [];
    public List<Recommendation>  Recommendations { get; set; } = [];
    public UserPreferences?      Preferences     { get; set; }
}
