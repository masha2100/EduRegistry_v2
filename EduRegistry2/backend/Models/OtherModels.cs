// Models/OtherModels.cs
namespace EduRegistry.API.Models;

public class Review
{
    public int     Id        { get; set; }
    public int     StudentId { get; set; }
    public int     CourseId  { get; set; }
    public int     Stars     { get; set; }
    public string? Comment   { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
    public Course  Course  { get; set; } = null!;
}

public class Recommendation
{
    public int    Id        { get; set; }
    public int    StudentId { get; set; }
    public int    CourseId  { get; set; }
    public double Score     { get; set; }
    public string Reason    { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
    public Course  Course  { get; set; } = null!;
}

public class UserPreferences
{
    public int    Id                   { get; set; }
    public int    StudentId            { get; set; }

    // Базові уподобання
    public string PreferredCategories  { get; set; } = "[]";
    public string PreferredDays        { get; set; } = "[]";
    public bool   NotificationsEnabled { get; set; } = true;

    // Відповіді опитування (Quiz) — зберігаємо як рядки
    public string? QuizGoal       { get; set; } // career | upskill | project | cert | hobby
    public string? QuizLevel      { get; set; } // beginner | elementary | intermediate | advanced
    public string? QuizTime       { get; set; } // 1-3 | 4-7 | 8-15 | 15+
    public string? QuizStyle      { get; set; } // practice | theory | mixed | visual
    public string? QuizDomains    { get; set; } // JSON: ["programming","data"]
    public string? QuizCareer     { get; set; } // frontend | data_scientist | designer | security_eng | other
    public string? QuizBlocker    { get; set; } // boring | time | hard | no_practice | nothing
    public bool   QuizCompleted   { get; set; } = false;

    public DateTime UpdatedAt     { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
}
