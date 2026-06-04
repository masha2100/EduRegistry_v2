using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EduRegistry.API.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentWeights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UserPreferences",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UserPreferences",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.CreateTable(
                name: "StudentWeights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    WeightRating = table.Column<double>(type: "float", nullable: false),
                    WeightPopularity = table.Column<double>(type: "float", nullable: false),
                    WeightCategory = table.Column<double>(type: "float", nullable: false),
                    WeightCareer = table.Column<double>(type: "float", nullable: false),
                    WeightDomain = table.Column<double>(type: "float", nullable: false),
                    WeightLevel = table.Column<double>(type: "float", nullable: false),
                    TotalEnrollments = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentWeights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentWeights_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 25, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 25, new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 30, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 30, new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 20, "Friday", new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 15, "Wednesday", new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AvailableSeats", "CourseId", "DayOfWeek", "StartDate" },
                values: new object[] { 20, 5, "Monday", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 20, "Thursday", new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 18, "Tuesday", new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 20, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AvailableSeats", "CourseId", "DayOfWeek", "StartDate" },
                values: new object[] { 35, 8, "Wednesday", new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CurrentStudents", "Description", "WhatYouLearn" },
                values: new object[] { new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7836), 0, "Сортування, пошук, графи, динамічне програмування.", "Алгоритми сортування;Графи;Динамічне програмування" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CurrentStudents", "Description", "WhatYouLearn" },
                values: new object[] { new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7873), 0, "SPA на React + TypeScript, хуки, маршрутизація.", "React Hooks;TypeScript;React Router" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.7999999999999998, "data", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7876), 5, 0, "Лінійна регресія, класифікація, нейронні мережі.", 20, "Вступ до машинного навчання", "Лінійна регресія;Класифікація;Scikit-learn" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.4000000000000004, "design", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7877), 3, 0, "Принципи дизайну, Figma, прототипування.", 15, "UI/UX Дизайн з нуля", "Figma;Прототипування;Юзабіліті" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "Title", "WhatYouLearn" },
                values: new object[] { 4.7000000000000002, "security", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7883), 4, 0, "OWASP, пентест, захист веб-додатків.", "Кібербезпека та етичний хакінг", "OWASP Top 10;Burp Suite;SQL Injection захист" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.5, "data", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7884), 3, 0, "Pandas, NumPy, Matplotlib — від нуля до дашборду.", 18, "Python для аналізу даних", "Pandas;NumPy;Matplotlib" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "Title", "WhatYouLearn" },
                values: new object[] { 4.5999999999999996, "networks", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7886), 4, 0, "Контейнеризація, оркестрація, CI/CD.", "Docker та Kubernetes", "Docker;Kubernetes;GitHub Actions" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.0999999999999996, "math", new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(7897), 4, 0, "Матриці, вектори, власні числа для ML.", 35, "Лінійна алгебра для ML", "Матриці;Вектори;SVD розклад" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 25, 11, 25, 36, 869, DateTimeKind.Utc).AddTicks(9047), "$2a$11$wCktnR87N2t4y3sRXIxpW.hewgKBxMD6qEbQjUz7MvfCxYiGJgd5G" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 25, 11, 25, 37, 21, DateTimeKind.Utc).AddTicks(8785), "$2a$11$uq2xBFHfnJqahe5Hm0Y0OePXm9Gp8Ujte1XI5a1aFgZouQytsKPGm" });

            migrationBuilder.UpdateData(
                table: "UserPreferences",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 5, 25, 11, 25, 37, 149, DateTimeKind.Utc).AddTicks(8249));

            migrationBuilder.CreateIndex(
                name: "IX_StudentWeights_StudentId",
                table: "StudentWeights",
                column: "StudentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentWeights");

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 7, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 7, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 8, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 8, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 15, "Tuesday", new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 28, "Friday", new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AvailableSeats", "CourseId", "DayOfWeek", "StartDate" },
                values: new object[] { 28, 4, "Wednesday", new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 12, "Tuesday", new DateTime(2026, 5, 23, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AvailableSeats", "DayOfWeek", "StartDate" },
                values: new object[] { 13, "Saturday", new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AvailableSeats", "StartDate" },
                values: new object[] { 4, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "CourseDates",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AvailableSeats", "CourseId", "DayOfWeek", "StartDate" },
                values: new object[] { 4, 7, "Tuesday", new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.InsertData(
                table: "CourseDates",
                columns: new[] { "Id", "AvailableSeats", "CourseId", "DayOfWeek", "IsActive", "StartDate" },
                values: new object[] { 12, 4, 8, "Wednesday", true, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CurrentStudents", "Description", "WhatYouLearn" },
                values: new object[] { new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4497), 18, "Основи алгоритмів: сортування, пошук, дерева, графи, динамічне програмування. Практика на Python та JavaScript. Підготовка до технічних співбесід.", "Аналіз складності алгоритмів;Сортування та пошук;Дерева та графи;Динамічне програмування;Підготовка до співбесід" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CurrentStudents", "Description", "WhatYouLearn" },
                values: new object[] { new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4540), 22, "Сучасна розробка SPA на React 18 з TypeScript. Hooks, Context, TanStack Query, маршрутизація, тестування. Реальний проєкт у портфоліо.", "React Hooks та Context;TypeScript для React;TanStack Query;React Router;Тестування з Vitest" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.2999999999999998, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4542), 3, 10, "Бекенд-розробка на Node.js: REST API, автентифікація JWT, робота з базами даних, Docker, деплой на хмару.", 25, "Node.js та Express API", "REST API з Express;JWT автентифікація;PostgreSQL + Prisma;Docker контейнери;Деплой на Railway" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.7000000000000002, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4544), 2, 12, "Перший курс програмування. Від встановлення Python до написання власних програм. Синтаксис, функції, ООП, робота з файлами та API.", 40, "Python для початківців", "Синтаксис Python;Функції та модулі;ООП в Python;Робота з файлами;Запити до API" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "Title", "WhatYouLearn" },
                values: new object[] { 4.4000000000000004, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4546), 3, 8, "Просунутий TypeScript: generic types, utility types, декоратори, інтеграція з фреймворками. Для тих хто вже знає JavaScript.", "TypeScript поглиблено", "Generic types;Utility types;Декоратори;Mapped types;Type guards" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.2000000000000002, "programming", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4565), 4, 7, "Розробка iOS та Android додатків на React Native з Expo. Навігація, нативні компоненти, публікація в App Store.", 20, "Мобільна розробка React Native", "Expo та React Native CLI;Навігація;Нативні API;Push-сповіщення;Публікація в сторах" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "Title", "WhatYouLearn" },
                values: new object[] { 4.7999999999999998, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4568), 5, 16, "Теорія та практика ML: лінійна та логістична регресія, дерева рішень, нейронні мережі. Scikit-learn, Pandas, візуалізація даних.", "Вступ до машинного навчання", "Лінійна регресія;Класифікація;Нейронні мережі;Scikit-learn;Оцінка моделей" });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AverageRating", "Category", "CreatedAt", "Credits", "CurrentStudents", "Description", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[] { 4.5, "data", new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(4570), 3, 14, "Pandas, NumPy, Matplotlib, Seaborn — повний стек для аналізу та візуалізації даних. Реальні датасети, дашборди, звіти.", 18, "Python для аналізу даних", "Pandas та NumPy;Очищення даних;Matplotlib та Seaborn;Статистичний аналіз;Дашборди" });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "AverageRating", "Category", "CreatedAt", "CreatedByAdminId", "Credits", "CurrentStudents", "Description", "Instructor", "IsActive", "MaxStudents", "Title", "WhatYouLearn" },
                values: new object[,]
                {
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
                table: "Enrollments",
                columns: new[] { "Id", "CourseDateId", "CourseId", "EnrolledAt", "Status", "StudentId" },
                values: new object[] { 1, 3, 2, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5149), "active", 2 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 15, 15, 43, 53, 831, DateTimeKind.Utc).AddTicks(3593), "$2a$11$FcSkzyhO4e6rHlg/uhsAIOtaw3tzUREZngyRjeIWck16a72pX6MA." });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 15, 15, 43, 53, 960, DateTimeKind.Utc).AddTicks(8101), "$2a$11$hFsh0MVtF.2FrTOwf4bQN.2MYgWl0b9fNgFMkYPakwkWr.K3lut1u" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 5, 15, 15, 43, 54, 87, DateTimeKind.Utc).AddTicks(3868), "olena@mail.com", "Олена", "Коваль", "$2a$11$WmycAmnjA9hi5aFFbHp13./Z53KQjKAryU0CZqLjREuGSkjgyTdWe", "student" },
                    { 4, new DateTime(2026, 5, 15, 15, 43, 54, 212, DateTimeKind.Utc).AddTicks(7919), "maxym@mail.com", "Максим", "Бойченко", "$2a$11$cuZAxwB8NK1s9fAcBuYaquLwTccakkyc/fm8SCpb2pnT/BkSyGDoG", "student" }
                });

            migrationBuilder.UpdateData(
                table: "UserPreferences",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5096));

            migrationBuilder.InsertData(
                table: "CourseDates",
                columns: new[] { "Id", "AvailableSeats", "CourseId", "DayOfWeek", "IsActive", "StartDate" },
                values: new object[,]
                {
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
                    { 2, true, "[\"design\",\"programming\"]", "[\"Tuesday\",\"Thursday\"]", null, null, false, null, null, null, null, null, 3, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5100) },
                    { 3, true, "[\"security\",\"networks\"]", "[\"Friday\",\"Saturday\"]", null, null, false, null, null, null, null, null, 4, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5101) }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "CourseDateId", "CourseId", "EnrolledAt", "Status", "StudentId" },
                values: new object[,]
                {
                    { 2, 15, 11, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5153), "active", 3 },
                    { 3, 18, 14, new DateTime(2026, 5, 15, 15, 43, 54, 348, DateTimeKind.Utc).AddTicks(5170), "active", 4 }
                });
        }
    }
}
