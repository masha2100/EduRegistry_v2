using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EduRegistry.API.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatYouLearn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Instructor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxStudents = table.Column<int>(type: "int", nullable: false),
                    CurrentStudents = table.Column<int>(type: "int", nullable: false),
                    Credits = table.Column<int>(type: "int", nullable: false),
                    AverageRating = table.Column<double>(type: "float(3)", precision: 3, scale: 1, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByAdminId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CourseDates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayOfWeek = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableSeats = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseDates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseDates_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Recommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<double>(type: "float(5)", precision: 5, scale: 4, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recommendations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recommendations_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Recommendations_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reviews_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    PreferredCategories = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferredDays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotificationsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    QuizGoal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizStyle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizDomains = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizCareer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizBlocker = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuizCompleted = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPreferences_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    CourseDateId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_CourseDates_CourseDateId",
                        column: x => x.CourseDateId,
                        principalTable: "CourseDates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Enrollments_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "AverageRating", "Category", "CreatedAt", "CreatedByAdminId", "Credits", "CurrentStudents", "Description", "Instructor", "IsActive", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[,]
                {
                    { 1, 4.5, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4497), 1, 4, 18, "Основи алгоритмів: сортування, пошук, дерева, графи, динамічне програмування. Практика на Python та JavaScript. Підготовка до технічних співбесід.", "Петро Іваненко", true, 25, "Алгоритми та структури даних", "Аналіз складності алгоритмів;Сортування та пошук;Дерева та графи;Динамічне програмування;Підготовка до співбесід" },
                    { 2, 4.5999999999999996, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4540), 1, 3, 22, "Сучасна розробка SPA на React 18 з TypeScript. Hooks, Context, TanStack Query, маршрутизація, тестування. Реальний проєкт у портфоліо.", "Петро Іваненко", true, 30, "Веб-розробка на React", "React Hooks та Context;TypeScript для React;TanStack Query;React Router;Тестування з Vitest" },
                    { 3, 4.2999999999999998, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4542), 1, 3, 10, "Бекенд-розробка на Node.js: REST API, автентифікація JWT, робота з базами даних, Docker, деплой на хмару.", "Петро Іваненко", true, 25, "Node.js та Express API", "REST API з Express;JWT автентифікація;PostgreSQL + Prisma;Docker контейнери;Деплой на Railway" },
                    { 4, 4.7000000000000002, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4544), 1, 2, 12, "Перший курс програмування. Від встановлення Python до написання власних програм. Синтаксис, функції, ООП, робота з файлами та API.", "Петро Іваненко", true, 40, "Python для початківців", "Синтаксис Python;Функції та модулі;ООП в Python;Робота з файлами;Запити до API" },
                    { 5, 4.4000000000000004, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4546), 1, 3, 8, "Просунутий TypeScript: generic types, utility types, декоратори, інтеграція з фреймворками. Для тих хто вже знає JavaScript.", "Петро Іваненко", true, 20, "TypeScript поглиблено", "Generic types;Utility types;Декоратори;Mapped types;Type guards" },
                    { 6, 4.2000000000000002, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4565), 1, 4, 7, "Розробка iOS та Android додатків на React Native з Expo. Навігація, нативні компоненти, публікація в App Store.", "Петро Іваненко", true, 20, "Мобільна розробка React Native", "Expo та React Native CLI;Навігація;Нативні API;Push-сповіщення;Публікація в сторах" },
                    { 7, 4.7999999999999998, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4568), 1, 5, 16, "Теорія та практика ML: лінійна та логістична регресія, дерева рішень, нейронні мережі. Scikit-learn, Pandas, візуалізація даних.", "Петро Іваненко", true, 20, "Вступ до машинного навчання", "Лінійна регресія;Класифікація;Нейронні мережі;Scikit-learn;Оцінка моделей" },
                    { 8, 4.5, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4570), 1, 3, 14, "Pandas, NumPy, Matplotlib, Seaborn — повний стек для аналізу та візуалізації даних. Реальні датасети, дашборди, звіти.", "Петро Іваненко", true, 18, "Python для аналізу даних", "Pandas та NumPy;Очищення даних;Matplotlib та Seaborn;Статистичний аналіз;Дашборди" },
                    { 9, 4.2999999999999998, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4572), 1, 3, 9, "PostgreSQL з нуля до просунутого рівня: запити, джойни, індекси, транзакції, оптимізація. Практика на реальних задачах.", "Петро Іваненко", true, 30, "SQL та бази даних", "SELECT та JOIN;Агрегатні функції;Індекси та оптимізація;Транзакції;Процедури та тригери" },
                    { 10, 4.9000000000000004, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4575), 1, 5, 11, "PyTorch для глибокого навчання: CNN, RNN, трансформери. Розпізнавання зображень, NLP, генеративні моделі.", "Петро Іваненко", true, 15, "Deep Learning та нейронні мережі", "PyTorch основи;Згорткові мережі CNN;Трансформери;NLP задачі;Fine-tuning LLM" },
                    { 11, 4.4000000000000004, "design", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4578), 1, 3, 6, "Принципи дизайну інтерфейсів, Figma від базового до просунутого, прототипування, юзабіліті-тестування. Портфоліо з 3 кейсів.", "Петро Іваненко", true, 15, "UI/UX Дизайн з нуля", "Принципи UI/UX;Figma майстерність;Прототипування;Юзабіліті тести;Портфоліо кейси" },
                    { 12, 4.0999999999999996, "design", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4580), 1, 3, 4, "Adobe Illustrator та Photoshop: логотипи, фірмовий стиль, друкована продукція. Теорія кольору, типографіка, композиція.", "Петро Іваненко", true, 20, "Графічний дизайн та брендинг", "Adobe Illustrator;Adobe Photoshop;Теорія кольору;Типографіка;Брендбук" },
                    { 13, 4.0, "design", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4583), 1, 3, 3, "Blender для початківців: моделювання, текстурування, освітлення, рендеринг. Від простих об'єктів до повноцінних сцен.", "Петро Іваненко", true, 20, "3D моделювання Blender", "Інтерфейс Blender;Моделювання mesh;Матеріали та текстури;Освітлення;Рендер Cycles" },
                    { 14, 4.7000000000000002, "security", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4585), 1, 4, 13, "Пентест, аналіз вразливостей, захист веб-додатків. Kali Linux, Burp Suite, OWASP Top 10. Підготовка до CEH сертифікації.", "Петро Іваненко", true, 20, "Кібербезпека та етичний хакінг", "OWASP Top 10;Kali Linux;Burp Suite;SQL Injection;XSS та CSRF захист" },
                    { 15, 4.5, "security", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4588), 1, 4, 5, "Безпека хмарних інфраструктур: IAM, шифрування, мережева безпека, моніторинг. Підготовка до AWS Security Specialty.", "Петро Іваненко", true, 15, "Хмарна безпека AWS/Azure", "AWS IAM та політики;Шифрування даних;VPC та мережева безпека;CloudTrail моніторинг;Compliance" },
                    { 16, 4.0999999999999996, "math", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4591), 1, 4, 8, "Матриці, вектори, власні числа та значення — фундамент машинного навчання. Практика в Python з NumPy. Без зубріння, тільки розуміння.", "Петро Іваненко", true, 40, "Лінійна алгебра для ML", "Матриці та операції;Вектори та простори;Власні числа;SVD розклад;Застосування в ML" },
                    { 17, 3.8999999999999999, "math", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4593), 1, 4, 6, "Від базових понять до статистичного вивчення гіпотез. Розподіли, довірчі інтервали, A/B тестування, регресійний аналіз.", "Петро Іваненко", true, 35, "Теорія ймовірностей та статистика", "Випадкові величини;Розподіли;Перевірка гіпотез;Довірчі інтервали;A/B тестування" },
                    { 18, 4.2000000000000002, "networks", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4595), 1, 3, 9, "Протоколи TCP/IP, DNS, HTTP/2, маршрутизація, налаштування мережевого обладнання. Підготовка до CCNA.", "Петро Іваненко", true, 25, "Комп'ютерні мережі TCP/IP", "Модель OSI/TCP-IP;DNS та DHCP;HTTP та HTTPS;Маршрутизація;Firewall налаштування" },
                    { 19, 4.5999999999999996, "networks", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4601), 1, 4, 12, "Контейнеризація з Docker, оркестрація з Kubernetes. CI/CD пайплайни, деплой мікросервісів, моніторинг.", "Петро Іваненко", true, 20, "Docker та Kubernetes", "Docker образи;Docker Compose;Kubernetes pods;Helm charts;CI/CD з GitHub Actions" },
                    { 20, 4.2999999999999998, "networks", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4603), 1, 3, 7, "Адміністрування Linux серверів: bash скрипти, управління процесами, мережа, безпека, автоматизація з Ansible.", "Петро Іваненко", true, 25, "Linux адміністрування", "Bash скриптинг;Управління процесами;SSH та безпека;Nginx веб-сервер;Ansible автоматизація" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 15, 15, 43, 53, 831, DateTimeKind.Utc).AddTicks(3593), "teacher@mail.com", "Петро", "Іваненко", "$2a$11$FcSkzyhO4e6rHlg/uhsAIOtaw3tzUREZngyRjeIWck16a72pX6MA.", "teacher" },
                    { 2, new DateTime(2026, 5, 15, 15, 43, 53, 960, DateTimeKind.Utc).AddTicks(8101), "student@mail.com", "Марія", "Рижкова", "$2a$11$hFsh0MVtF.2FrTOwf4bQN.2MYgWl0b9fNgFMkYPakwkWr.K3lut1u", "student" },
                    { 3, new DateTime(2026, 5, 15, 15, 43, 54, 87, DateTimeKind.Utc).AddTicks(3868), "olena@mail.com", "Олена", "Коваль", "$2a$11$WmycAmnjA9hi5aFFbHp13./Z53KQjKAryU0CZqLjREuGSkjgyTdWe", "student" },
                    { 4, new DateTime(2026, 5, 15, 15, 43, 54, 212, DateTimeKind.Utc).AddTicks(7919), "maxym@mail.com", "Максим", "Бойченко", "$2a$11$cuZAxwB8NK1s9fAcBuYaquLwTccakkyc/fm8SCpb2pnT/BkSyGDoG", "student" }
                });

            migrationBuilder.InsertData(
                table: "CourseDates",
                columns: new[] { "Id", "AvailableSeats", "CourseId", "DayOfWeek", "IsActive", "StartDate" },
                values: new object[,]
                {
                    { 1, 7, 1, "Monday", true, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 2, 7, 1, "Wednesday", true, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 3, 8, 2, "Thursday", true, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 4, 8, 2, "Monday", true, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 5, 15, 3, "Tuesday", true, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 6, 28, 4, "Friday", true, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 7, 28, 4, "Wednesday", true, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 8, 12, 5, "Tuesday", true, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 9, 13, 6, "Saturday", true, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 10, 4, 7, "Friday", true, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 11, 4, 7, "Tuesday", true, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 12, 4, 8, "Wednesday", true, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 13, 21, 9, "Monday", true, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 14, 4, 10, "Thursday", true, new DateTime(2026, 5, 26, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 15, 9, 11, "Wednesday", true, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 16, 16, 12, "Friday", true, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 17, 17, 13, "Saturday", true, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 18, 7, 14, "Monday", true, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 19, 7, 14, "Thursday", true, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 20, 10, 15, "Tuesday", true, new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 21, 32, 16, "Wednesday", true, new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 22, 29, 17, "Monday", true, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 23, 16, 18, "Friday", true, new DateTime(2026, 5, 24, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 24, 8, 19, "Tuesday", true, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 25, 18, 20, "Thursday", true, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Local) }
                });

            migrationBuilder.InsertData(
                table: "UserPreferences",
                columns: new[] { "Id", "NotificationsEnabled", "PreferredCategories", "PreferredDays", "QuizBlocker", "QuizCareer", "QuizCompleted", "QuizDomains", "QuizGoal", "QuizLevel", "QuizStyle", "QuizTime", "StudentId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, true, "[\"programming\",\"data\"]", "[\"Monday\",\"Wednesday\"]", null, null, false, null, null, null, null, null, 2, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5096) },
                    { 2, true, "[\"design\",\"programming\"]", "[\"Tuesday\",\"Thursday\"]", null, null, false, null, null, null, null, null, 3, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5100) },
                    { 3, true, "[\"security\",\"networks\"]", "[\"Friday\",\"Saturday\"]", null, null, false, null, null, null, null, null, 4, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5101) }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "CourseDateId", "CourseId", "EnrolledAt", "Status", "StudentId" },
                values: new object[,]
                {
                    { 1, 3, 2, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5149), "active", 2 },
                    { 2, 15, 11, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5153), "active", 3 },
                    { 3, 18, 14, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5170), "active", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseDates_CourseId",
                table: "CourseDates",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseDateId",
                table: "Enrollments",
                column: "CourseDateId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseId",
                table: "Enrollments",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId_CourseId",
                table: "Enrollments",
                columns: new[] { "StudentId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recommendations_CourseId",
                table: "Recommendations",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Recommendations_StudentId",
                table: "Recommendations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CourseId",
                table: "Reviews",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_StudentId_CourseId",
                table: "Reviews",
                columns: new[] { "StudentId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_StudentId",
                table: "UserPreferences",
                column: "StudentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "Recommendations");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DropTable(
                name: "CourseDates");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
