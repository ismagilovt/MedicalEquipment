using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMvcApp.Migrations
{
    public partial class AddMaintenanceHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "maintenance_records",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                    MedicalEquipmentId = table.Column<int>(type: "INTEGER", nullable: false),
                    MaintenanceDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ContractName = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ContractNumber = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    ContractValidFrom = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ContractValidUntil = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Organization = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maintenance_records", x => x.Id);
                    table.ForeignKey(
                        name: "FK_maintenance_records_medical_equipment_MedicalEquipmentId",
                        column: x => x.MedicalEquipmentId,
                        principalTable: "medical_equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_records_MedicalEquipmentId",
                table: "maintenance_records",
                column: "MedicalEquipmentId");

            // Переносим уже сохранённую дату последнего ТО в новую историю.
            migrationBuilder.Sql("""
                INSERT INTO maintenance_records
                    (MedicalEquipmentId, MaintenanceDate, ContractName, ContractNumber, ContractValidUntil, Organization, Notes)
                SELECT
                    Id,
                    LastMaintenanceDate,
                    CASE
                        WHEN MaintenanceContractNumber IS NOT NULL AND TRIM(MaintenanceContractNumber) <> ''
                            THEN 'Договор № ' || MaintenanceContractNumber
                        WHEN MaintenanceOrganization IS NOT NULL AND TRIM(MaintenanceOrganization) <> ''
                            THEN MaintenanceOrganization
                        ELSE 'Договор ТО'
                    END,
                    MaintenanceContractNumber,
                    MaintenanceContractValidUntil,
                    MaintenanceOrganization,
                    MaintenanceNotes
                FROM medical_equipment
                WHERE LastMaintenanceDate IS NOT NULL;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "maintenance_records");
        }
    }
}
