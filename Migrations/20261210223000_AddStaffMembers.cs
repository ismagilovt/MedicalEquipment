using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMvcApp.Migrations
{
    public partial class AddStaffMembers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "staff_members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PersonnelNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    StaffCategory = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    MedicalSpecialty = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Department = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    EmploymentType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    HireDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TerminationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Education = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    QualificationCategory = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    AccreditationValidUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastMedicalExamDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    NextMedicalExamDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SoutClass = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SoutDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_staff_members", x => x.Id));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "staff_members");
        }
    }
}