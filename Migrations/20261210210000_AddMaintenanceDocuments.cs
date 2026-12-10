using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMvcApp.Migrations
{
    public partial class AddMaintenanceDocuments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(name: "MaintenanceOrganization", table: "medical_equipment", type: "TEXT", maxLength: 10000, nullable: true);
            migrationBuilder.AddColumn<string>(name: "MaintenanceContractNumber", table: "medical_equipment", type: "TEXT", maxLength: 5000, nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "MaintenanceContractValidUntil", table: "medical_equipment", type: "TEXT", nullable: true);
            migrationBuilder.AddColumn<string>(name: "MaintenanceContractFilePath", table: "medical_equipment", type: "TEXT", maxLength: 50000, nullable: true);
            migrationBuilder.AddColumn<string>(name: "MaintenanceActFilePath", table: "medical_equipment", type: "TEXT", maxLength: 50000, nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "MaintenanceOrganization", table: "medical_equipment");
            migrationBuilder.DropColumn(name: "MaintenanceContractNumber", table: "medical_equipment");
            migrationBuilder.DropColumn(name: "MaintenanceContractValidUntil", table: "medical_equipment");
            migrationBuilder.DropColumn(name: "MaintenanceContractFilePath", table: "medical_equipment");
            migrationBuilder.DropColumn(name: "MaintenanceActFilePath", table: "medical_equipment");
        }
    }
}