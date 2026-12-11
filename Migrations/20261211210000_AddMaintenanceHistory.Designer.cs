using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MyMvcApp.Data;

#nullable disable

namespace MyMvcApp.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261211210000_AddMaintenanceHistory")]
    partial class AddMaintenanceHistory
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "10.0.10");
            modelBuilder.Entity("MyMvcApp.Models.MaintenanceRecord", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
                b.Property<int>("MedicalEquipmentId").HasColumnType("INTEGER");
                b.Property<DateTime>("MaintenanceDate").HasColumnType("TEXT");
                b.Property<string>("ContractName").IsRequired().HasMaxLength(500).HasColumnType("TEXT");
                b.Property<string>("ContractNumber").HasMaxLength(200).HasColumnType("TEXT");
                b.Property<DateTime?>("ContractValidFrom").HasColumnType("TEXT");
                b.Property<DateTime?>("ContractValidUntil").HasColumnType("TEXT");
                b.Property<string>("Organization").HasMaxLength(500).HasColumnType("TEXT");
                b.Property<string>("Notes").HasMaxLength(2000).HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("MedicalEquipmentId");
                b.ToTable("maintenance_records");
            });
        }
    }
}
