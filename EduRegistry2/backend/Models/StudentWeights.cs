namespace EduRegistry.API.Models;

public class StudentWeights
{
    public int    Id        { get; set; }
    public int    StudentId { get; set; }

    public double WeightRating     { get; set; } = 0.25;
    public double WeightPopularity { get; set; } = 0.15;
    public double WeightCategory   { get; set; } = 0.10;
    public double WeightCareer     { get; set; } = 0.15;
    public double WeightDomain     { get; set; } = 0.20;
    public double WeightLevel      { get; set; } = 0.08;

    public int TotalEnrollments { get; set; } = 0;
    public DateTime UpdatedAt   { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
}