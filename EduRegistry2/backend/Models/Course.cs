// Models/Course.cs
namespace EduRegistry.API.Models;

public class Course
{
    public int    Id               { get; set; }
    public string Title            { get; set; } = "";
    public string Description      { get; set; } = "";
    // Що вивчить студент — рядки через крапку з комою
    public string WhatYouLearn     { get; set; } = "";
    public string Category         { get; set; } = "";
    public string Instructor       { get; set; } = "";
    public int    MaxStudents      { get; set; }
    public int    CurrentStudents  { get; set; } = 0;
    public int    Credits          { get; set; } = 3;
    public double AverageRating    { get; set; } = 0;
    public bool   IsActive         { get; set; } = true;
    public DateTime CreatedAt      { get; set; } = DateTime.UtcNow;
    public int    CreatedByAdminId { get; set; }

    public List<CourseDate>     CourseDates     { get; set; } = [];
    public List<Enrollment>     Enrollments     { get; set; } = [];
    public List<Review>         Reviews         { get; set; } = [];
    public List<Recommendation> Recommendations { get; set; } = [];
}