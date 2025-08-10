using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRegistration.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DepartmentName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    StudentId = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FirstName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateOfBirth = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "Active")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "CreatedAt", "DepartmentName", "Description" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5470), "Computer Science", "Software development and computer systems" },
                    { 2, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5470), "Business Administration", "Business management and administration" },
                    { 3, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5480), "Engineering", "Various engineering disciplines" },
                    { 4, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5480), "Arts & Literature", "Creative arts and literature studies" },
                    { 5, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5480), "Mathematics", "Mathematical sciences and applications" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "CreatedAt", "DateOfBirth", "DepartmentId", "Email", "FirstName", "LastName", "PhoneNumber", "Status", "StudentId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5560), new DateTime(2000, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "john.smith@university.edu", "John", "Smith", "555-0101", "Active", "CS001" },
                    { 2, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5560), new DateTime(1999, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "sarah.johnson@university.edu", "Sarah", "Johnson", "555-0102", "Active", "BA002" },
                    { 3, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5570), new DateTime(2001, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "mike.brown@university.edu", "Mike", "Brown", "555-0103", "Active", "EN003" },
                    { 4, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5570), new DateTime(2000, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "emma.davis@university.edu", "Emma", "Davis", "555-0104", "Inactive", "AL004" },
                    { 5, new DateTime(2025, 8, 10, 23, 26, 17, 850, DateTimeKind.Local).AddTicks(5570), new DateTime(1998, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "david.wilson@university.edu", "David", "Wilson", "555-0105", "Graduated", "MA005" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentName",
                table: "Departments",
                column: "DepartmentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentId",
                table: "Students",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_StudentId",
                table: "Students",
                column: "StudentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
