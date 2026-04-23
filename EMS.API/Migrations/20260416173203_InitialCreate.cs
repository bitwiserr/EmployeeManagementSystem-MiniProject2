using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMS.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "Department", "Designation", "Email", "FirstName", "JoinDate", "LastName", "Phone", "Salary", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2469), "Engineering", "Software Engineer", "ambika@company.com", "Paila", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nookambika", "5698236010", 1200000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2471) },
                    { 2, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2482), "Marketing", "Marketing Manager", "paidi@company.com", "paidi", new DateTime(2021, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ambika", "9876543211", 950000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2483) },
                    { 3, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2486), "HR", "HR Executive", "anita@company.com", "modi", new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anitha", "9876543212", 650000m, "Inactive", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2486) },
                    { 4, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2489), "Engineering", "Software Engineer", "varun@company.com", "sodi", new DateTime(2022, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "varun", "5698236010", 2200000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2489) },
                    { 5, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2493), "Engineering", "Software Engineer", "trisha@company.com", "paila", new DateTime(2021, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "trisha", "5698236010", 1100000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2493) },
                    { 6, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2495), "Engineering", "Software Engineer", "srinu@company.com", "boddu", new DateTime(2023, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Srinu", "5698236010", 1400000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2495) },
                    { 7, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2498), "Marketing", "Marketing Manager", "neeli@company.com", "neeli", new DateTime(2024, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "vaishnavi", "5698236010", 1300000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2498) },
                    { 8, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2501), "Marketing", "Marketing Manager", "singam@company.com", "singam", new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priyanka", "5698236010", 300000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2501) },
                    { 9, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2503), "Engineering", "Software Engineer", "venkat@company.com", "bandi", new DateTime(2022, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Venkat", "5698236010", 570000m, "Inactive", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2504) },
                    { 10, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2505), "Engineering", "Software Engineer", "madhu@company.com", "boddu", new DateTime(2021, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "madhu", "5698236010", 2100000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2506) },
                    { 11, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2507), "Marketing", "Marketing Manager", "umesh@company.com", "umesh", new DateTime(2023, 3, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "chanrs", "5698236010", 760000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2508) },
                    { 12, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2510), "Engineering", "Software Engineer", "ramu@company.com", "Reddy", new DateTime(2012, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ramu", "5698236010", 980000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2510) },
                    { 13, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2512), "HR", "HR Executive", "ranga@company.com", "Ranga", new DateTime(2018, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "varshini", "5698236010", 4200000m, "Inactive", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2512) },
                    { 14, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2515), "Marketing", "Marketing Manager", "pakodi@company.com", "Palli", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pakodi", "5698236010", 2400000m, "Active", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2515) },
                    { 15, new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2517), "HR", "HR Executive", "arjun@company.com", "Allu", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Arjun", "3201963142", 3200000m, "Inactive", new DateTime(2026, 4, 16, 17, 32, 2, 960, DateTimeKind.Utc).AddTicks(2517) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Username",
                table: "AppUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
