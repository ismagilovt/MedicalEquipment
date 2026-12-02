using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMvcApp.Migrations
{
    /// <summary>
    /// Увеличение максимальной длины текстовых полей.
    /// Написана вручную (без dotnet ef): в SQLite тип колонок не меняется (TEXT),
    /// меняются только метаданные модели. Если `dotnet ef migrations add Check` после неё
    /// создаёт непустую миграцию — значит, расхождение, сообщите.
    /// </summary>
    public partial class FieldLengths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "CertificateFilePath",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "ClassRisk",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "CountryOfOrigin",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "InventoryNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "InventoryType",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Komplect",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "MaintenanceNotes",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "ManualFilePath",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Manufacturer",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: false);
            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "OkofCode",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "TechnicalSpecification",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 1000,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 5000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "CertificateFilePath",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "ClassRisk",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "CountryOfOrigin",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "InventoryNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 5000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "InventoryType",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Komplect",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "MaintenanceNotes",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "ManualFilePath",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Manufacturer",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: false);
            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "OkofCode",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 10000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 5000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 5000,
                oldNullable: true);
            migrationBuilder.AlterColumn<string>(
                name: "TechnicalSpecification",
                table: "medical_equipment",
                type: "TEXT",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100000,
                oldNullable: true);
        }
    }
}
