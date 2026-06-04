using Microsoft.EntityFrameworkCore;
using EduRegistry.API.Models;

namespace EduRegistry.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student>         Students        => Set<Student>();
    public DbSet<Course>          Courses         => Set<Course>();
    public DbSet<CourseDate>      CourseDates     => Set<CourseDate>();
    public DbSet<Enrollment>      Enrollments     => Set<Enrollment>();
    public DbSet<Review>          Reviews         => Set<Review>();
    public DbSet<Recommendation>  Recommendations => Set<Recommendation>();
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
    public DbSet<StudentWeights>  StudentWeights  => Set<StudentWeights>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Student>().HasIndex(s => s.Email).IsUnique();

        m.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();

        m.Entity<Enrollment>()
            .HasOne(e => e.Student).WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Enrollment>()
            .HasOne(e => e.Course).WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Review>()
            .HasIndex(r => new { r.StudentId, r.CourseId }).IsUnique();

        m.Entity<Review>()
            .HasOne(r => r.Student).WithMany(s => s.Reviews)
            .HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Review>()
            .HasOne(r => r.Course).WithMany(c => c.Reviews)
            .HasForeignKey(r => r.CourseId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Recommendation>()
            .HasOne(r => r.Student).WithMany(s => s.Recommendations)
            .HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Recommendation>()
            .HasOne(r => r.Course).WithMany(c => c.Recommendations)
            .HasForeignKey(r => r.CourseId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<UserPreferences>()
            .HasIndex(p => p.StudentId).IsUnique();

        m.Entity<UserPreferences>()
            .HasOne(p => p.Student).WithOne(s => s.Preferences)
            .HasForeignKey<UserPreferences>(p => p.StudentId)
            .OnDelete(DeleteBehavior.NoAction);

        m.Entity<StudentWeights>()
            .HasIndex(w => w.StudentId).IsUnique();

        m.Entity<StudentWeights>()
            .HasOne(w => w.Student).WithMany()
            .HasForeignKey(w => w.StudentId).OnDelete(DeleteBehavior.NoAction);

        m.Entity<Course>()
            .Property(c => c.AverageRating).HasPrecision(3, 1);

        m.Entity<Recommendation>()
            .Property(r => r.Score).HasPrecision(5, 4);

        // SEED
        m.Entity<Student>().HasData(
            new Student { Id=1, FirstName="Петро", LastName="Іваненко",
                Email="teacher@mail.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("123456"),
                Role="teacher" },
            new Student { Id=2, FirstName="Марія", LastName="Рижкова",
                Email="student@mail.com",
                PasswordHash=BCrypt.Net.BCrypt.HashPassword("123456"),
                Role="student" }
        );

        m.Entity<Course>().HasData(
            new Course { Id=1, Title="Алгоритми та структури даних",
                Category="programming", Instructor="Петро Іваненко",
                Description="Сортування, пошук, графи, динамічне програмування.",
                WhatYouLearn="Алгоритми сортування;Графи;Динамічне програмування",
                MaxStudents=25, CurrentStudents=0, Credits=4,
                AverageRating=4.5, CreatedByAdminId=1 },
            new Course { Id=2, Title="Веб-розробка на React",
                Category="programming", Instructor="Петро Іваненко",
                Description="SPA на React + TypeScript, хуки, маршрутизація.",
                WhatYouLearn="React Hooks;TypeScript;React Router",
                MaxStudents=30, CurrentStudents=0, Credits=3,
                AverageRating=4.6, CreatedByAdminId=1 },
            new Course { Id=3, Title="Вступ до машинного навчання",
                Category="data", Instructor="Петро Іваненко",
                Description="Лінійна регресія, класифікація, нейронні мережі.",
                WhatYouLearn="Лінійна регресія;Класифікація;Scikit-learn",
                MaxStudents=20, CurrentStudents=0, Credits=5,
                AverageRating=4.8, CreatedByAdminId=1 },
            new Course { Id=4, Title="UI/UX Дизайн з нуля",
                Category="design", Instructor="Петро Іваненко",
                Description="Принципи дизайну, Figma, прототипування.",
                WhatYouLearn="Figma;Прототипування;Юзабіліті",
                MaxStudents=15, CurrentStudents=0, Credits=3,
                AverageRating=4.4, CreatedByAdminId=1 },
            new Course { Id=5, Title="Кібербезпека та етичний хакінг",
                Category="security", Instructor="Петро Іваненко",
                Description="OWASP, пентест, захист веб-додатків.",
                WhatYouLearn="OWASP Top 10;Burp Suite;SQL Injection захист",
                MaxStudents=20, CurrentStudents=0, Credits=4,
                AverageRating=4.7, CreatedByAdminId=1 },
            new Course { Id=6, Title="Python для аналізу даних",
                Category="data", Instructor="Петро Іваненко",
                Description="Pandas, NumPy, Matplotlib — від нуля до дашборду.",
                WhatYouLearn="Pandas;NumPy;Matplotlib",
                MaxStudents=18, CurrentStudents=0, Credits=3,
                AverageRating=4.5, CreatedByAdminId=1 },
            new Course { Id=7, Title="Docker та Kubernetes",
                Category="networks", Instructor="Петро Іваненко",
                Description="Контейнеризація, оркестрація, CI/CD.",
                WhatYouLearn="Docker;Kubernetes;GitHub Actions",
                MaxStudents=20, CurrentStudents=0, Credits=4,
                AverageRating=4.6, CreatedByAdminId=1 },
            new Course { Id=8, Title="Лінійна алгебра для ML",
                Category="math", Instructor="Петро Іваненко",
                Description="Матриці, вектори, власні числа для ML.",
                WhatYouLearn="Матриці;Вектори;SVD розклад",
                MaxStudents=35, CurrentStudents=0, Credits=4,
                AverageRating=4.1, CreatedByAdminId=1 }
        );

        var today = DateTime.Today;
        m.Entity<CourseDate>().HasData(
            new CourseDate { Id=1,  CourseId=1, StartDate=today.AddDays(7),  DayOfWeek="Monday",    AvailableSeats=25 },
            new CourseDate { Id=2,  CourseId=1, StartDate=today.AddDays(14), DayOfWeek="Wednesday", AvailableSeats=25 },
            new CourseDate { Id=3,  CourseId=2, StartDate=today.AddDays(5),  DayOfWeek="Thursday",  AvailableSeats=30 },
            new CourseDate { Id=4,  CourseId=2, StartDate=today.AddDays(12), DayOfWeek="Monday",    AvailableSeats=30 },
            new CourseDate { Id=5,  CourseId=3, StartDate=today.AddDays(10), DayOfWeek="Friday",    AvailableSeats=20 },
            new CourseDate { Id=6,  CourseId=4, StartDate=today.AddDays(8),  DayOfWeek="Wednesday", AvailableSeats=15 },
            new CourseDate { Id=7,  CourseId=5, StartDate=today.AddDays(6),  DayOfWeek="Monday",    AvailableSeats=20 },
            new CourseDate { Id=8,  CourseId=5, StartDate=today.AddDays(13), DayOfWeek="Thursday",  AvailableSeats=20 },
            new CourseDate { Id=9,  CourseId=6, StartDate=today.AddDays(4),  DayOfWeek="Tuesday",   AvailableSeats=18 },
            new CourseDate { Id=10, CourseId=7, StartDate=today.AddDays(9),  DayOfWeek="Friday",    AvailableSeats=20 },
            new CourseDate { Id=11, CourseId=8, StartDate=today.AddDays(11), DayOfWeek="Wednesday", AvailableSeats=35 }
        );

        m.Entity<UserPreferences>().HasData(
            new UserPreferences { Id=1, StudentId=2,
                PreferredCategories="[\"programming\",\"data\"]",
                PreferredDays="[\"Monday\",\"Wednesday\"]" }
        );
    }
}