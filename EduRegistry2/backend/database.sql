-- database.sql — виконати в SQL Server Management Studio

CREATE DATABASE EduRegistry;
GO
USE EduRegistry;
GO

-- 1. Students (Students замість Users — відповідно до Розділу 2)
CREATE TABLE Students (
    Id           INT PRIMARY KEY IDENTITY,
    FirstName    NVARCHAR(50)  NOT NULL,
    LastName     NVARCHAR(50)  NOT NULL,
    Email        NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    -- Обидві ролі реєструються: 'student' | 'admin'
    Role         NVARCHAR(20)  NOT NULL DEFAULT 'student',
    CreatedAt    DATETIME      DEFAULT GETUTCDATE()
);

-- 2. Courses
CREATE TABLE Courses (
    Id               INT PRIMARY KEY IDENTITY,
    Title            NVARCHAR(200) NOT NULL,
    Description      NVARCHAR(1000),
    Category         NVARCHAR(50)  NOT NULL,
    Instructor       NVARCHAR(100) NOT NULL,
    MaxStudents      INT           NOT NULL,
    CurrentStudents  INT           NOT NULL DEFAULT 0,
    Credits          INT           NOT NULL DEFAULT 3,
    -- AverageRating — агреговане, перераховується при новому відгуку
    AverageRating    DECIMAL(3,1)  NOT NULL DEFAULT 0,
    IsActive         BIT           NOT NULL DEFAULT 1,
    CreatedByAdminId INT           NOT NULL,
    CreatedAt        DATETIME      DEFAULT GETUTCDATE()
);

-- 3. CourseDates — дати проведення курсу
CREATE TABLE CourseDates (
    Id             INT PRIMARY KEY IDENTITY,
    CourseId       INT          NOT NULL REFERENCES Courses(Id) ON DELETE CASCADE,
    StartDate      DATETIME     NOT NULL,
    DayOfWeek      NVARCHAR(20) NOT NULL,
    -- AvailableSeats декрементується при кожному записі (алг. 2.3.2)
    AvailableSeats INT          NOT NULL,
    IsActive       BIT          NOT NULL DEFAULT 1
);

-- 4. Enrollments — записи студентів на курси
CREATE TABLE Enrollments (
    Id         INT PRIMARY KEY IDENTITY,
    StudentId  INT          NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    CourseId   INT          NOT NULL REFERENCES Courses(Id),
    DateId     INT          NOT NULL REFERENCES CourseDates(Id),
    Status     NVARCHAR(20) NOT NULL DEFAULT 'active', -- active|cancelled|completed
    EnrolledAt DATETIME     DEFAULT GETUTCDATE(),
    -- Унікальність: студент не може записатись двічі на той самий курс
    UNIQUE (StudentId, CourseId)
);
CREATE INDEX IX_Enrollments_StudentId ON Enrollments(StudentId);
CREATE INDEX IX_Enrollments_CourseId  ON Enrollments(CourseId);

-- 5. Reviews — відгуки та оцінки
CREATE TABLE Reviews (
    Id        INT PRIMARY KEY IDENTITY,
    StudentId INT           NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    CourseId  INT           NOT NULL REFERENCES Courses(Id),
    Stars     INT           NOT NULL CHECK (Stars BETWEEN 1 AND 5),
    Comment   NVARCHAR(500),
    CreatedAt DATETIME      DEFAULT GETUTCDATE(),
    UNIQUE (StudentId, CourseId)
);

-- 6. Recommendations — результати алгоритму рекомендацій (алг. 2.3.4)
-- Score = Rating*0.5 + Popularity*0.3 + CategoryMatch*0.2
CREATE TABLE Recommendations (
    Id        INT PRIMARY KEY IDENTITY,
    StudentId INT            NOT NULL REFERENCES Students(Id) ON DELETE CASCADE,
    CourseId  INT            NOT NULL REFERENCES Courses(Id),
    Score     DECIMAL(5,4)   NOT NULL,
    Reason    NVARCHAR(200),
    CreatedAt DATETIME       DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Recommendations_StudentId ON Recommendations(StudentId);

-- 7. UserPreferences — уподобання студента (JSON-рядки)
CREATE TABLE UserPreferences (
    Id                   INT PRIMARY KEY IDENTITY,
    StudentId            INT          NOT NULL UNIQUE REFERENCES Students(Id) ON DELETE CASCADE,
    -- ["programming","data"]
    PreferredCategories  NVARCHAR(500) NOT NULL DEFAULT '[]',
    -- ["Monday","Wednesday"]
    PreferredDays        NVARCHAR(200) NOT NULL DEFAULT '[]',
    NotificationsEnabled BIT           NOT NULL DEFAULT 1,
    UpdatedAt            DATETIME      DEFAULT GETUTCDATE()
);

-- Тестові дані
INSERT INTO Students (FirstName, LastName, Email, PasswordHash, Role) VALUES
('Адмін',  'Системи',  'admin@mail.com',   '$2a$11$HASH_admin123',  'admin'),
('Марія',  'Рижкова',  'student@mail.com', '$2a$11$HASH_123456',    'student'),
('Олена',  'Петренко', 'olena@mail.com',   '$2a$11$HASH_123456',    'student');

INSERT INTO Courses (Title, Category, Instructor, Description, MaxStudents, Credits, AverageRating, CreatedByAdminId) VALUES
('Алгоритми та структури даних', 'programming', 'Петро Іваненко', 'Сортування, пошук, графи.', 25, 4, 4.5, 1),
('Вступ до машинного навчання',  'data',        'Олена Лисенко',  'Регресія, класифікація.',   20, 5, 4.8, 1),
('Веб-розробка на React',        'programming', 'Ігор Марченко',  'SPA React + TypeScript.',   30, 3, 4.2, 1),
('UI/UX Дизайн',                 'design',      'Наталія Тимченко','Figma, прототипування.',   15, 3, 4.0, 1),
('Лінійна алгебра',              'math',        'Василь Гриценко','Матриці, вектори.',         40, 4, 3.8, 1),
('Кібербезпека',                 'security',    'Дмитро Павленко','Шифрування, пентест.',      20, 4, 4.6, 1);

INSERT INTO CourseDates (CourseId, StartDate, DayOfWeek, AvailableSeats) VALUES
(1, DATEADD(day,  7, GETDATE()), 'Monday',    25),
(1, DATEADD(day, 14, GETDATE()), 'Wednesday', 25),
(2, DATEADD(day,  5, GETDATE()), 'Friday',    20),
(2, DATEADD(day, 12, GETDATE()), 'Tuesday',   20),
(3, DATEADD(day,  3, GETDATE()), 'Thursday',  30),
(4, DATEADD(day,  8, GETDATE()), 'Wednesday', 15),
(5, DATEADD(day,  6, GETDATE()), 'Tuesday',   40),
(6, DATEADD(day,  9, GETDATE()), 'Friday',    20),
(6, DATEADD(day, 16, GETDATE()), 'Monday',    20);

INSERT INTO UserPreferences (StudentId, PreferredCategories, PreferredDays) VALUES
(2, '["programming","data"]', '["Monday","Wednesday"]'),
(3, '["design","programming"]', '["Tuesday","Thursday"]');
