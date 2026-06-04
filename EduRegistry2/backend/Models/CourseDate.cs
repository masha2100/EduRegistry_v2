// Models/CourseDate.cs
namespace EduRegistry.API.Models;

public class CourseDate
{
    public int      Id             { get; set; }
    public int      CourseId       { get; set; }
    public DateTime StartDate      { get; set; }
    public string   DayOfWeek      { get; set; } = ""; // "Monday" etc.
    public int      AvailableSeats { get; set; }
    public bool     IsActive       { get; set; } = true;

    public Course           Course      { get; set; } = null!;
    public List<Enrollment> Enrollments { get; set; } = [];
}
