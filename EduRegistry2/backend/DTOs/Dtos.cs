namespace EduRegistry.API.DTOs;

public record RegisterDto(string FirstName, string LastName,
    string Email, string Password, string Role);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(int Id, string FullName,
    string Email, string Role, string Token);

public record CourseDto(
    int Id, string Title, string Category, string Instructor,
    string Description, string WhatYouLearn,
    int MaxStudents, int CurrentStudents,
    int Credits, double AverageRating, int ReviewCount, bool IsActive);

public record CreateCourseDto(
    string Title, string Category, string Instructor,
    string Description, string WhatYouLearn,
    int MaxStudents, int Credits);

public record CourseDateDto(
    int Id, int CourseId, string StartDate,
    string DayOfWeek, int AvailableSeats);

public record CreateCourseDateDto(
    int CourseId, string StartDate,
    string DayOfWeek, int AvailableSeats);

public record EnrollDto(int CourseId, int DateId);

public record EnrollmentDto(
    int Id, int CourseId, string CourseTitle, string Category,
    string Instructor, int DateId, string StartDate,
    string DayOfWeek, string Status, DateTime EnrolledAt);

public record UpsertReviewDto(int CourseId, int Stars, string? Comment);

public record ReviewDto(int Id, int StudentId, string StudentName,
    int Stars, string? Comment, DateTime CreatedAt);

public record CourseReviewSummaryDto(
    double Average, int TotalCount,
    int Count5, int Count4, int Count3, int Count2, int Count1,
    List<ReviewDto> Reviews);

public record ScoreBreakdownDto(
    int RatingPct, int PopularityPct, int CategoryPct,
    int CareerPct, int DomainPct, int LevelPct,
    int ReviewSignalPct, int TotalPct);

public record RecommendationDto(
    int CourseId, string Title, string Category, string Instructor,
    string Description, string WhatYouLearn,
    double AverageRating, int ReviewCount, int AvailableSeats,
    int Percentage, string Reason,
    List<string> ReviewSignals,
    ScoreBreakdownDto Breakdown);

public record UpdatePreferencesDto(
    List<string> PreferredCategories,
    List<string> PreferredDays,
    bool NotificationsEnabled);

public record PreferencesDto(
    List<string> PreferredCategories,
    List<string> PreferredDays,
    bool NotificationsEnabled,
    bool QuizCompleted,
    string? QuizGoal, string? QuizLevel, string? QuizCareer);

public record SaveQuizDto(
    string Goal, string Level, string Time, string Style,
    List<string> Domains, string Career, string Blocker);

public record AdminStatsDto(
    int TotalCourses, int TotalStudents, int TotalEnrollments,
    int TotalReviews, double OverallAvgRating,
    List<CategoryStatDto> ByCategory);

public record CategoryStatDto(string Category, int CourseCount, int EnrollmentCount);