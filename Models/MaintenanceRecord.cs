using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models;

[Table("maintenance_records")]
public class MaintenanceRecord
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MedicalEquipmentId { get; set; }

    [ForeignKey(nameof(MedicalEquipmentId))]
    public MedicalEquipment? MedicalEquipment { get; set; }

    [Required(ErrorMessage = "Укажите дату проведения ТО")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата проведения ТО")]
    public DateTime MaintenanceDate { get; set; }

    [Required(ErrorMessage = "Укажите название договора ТО")]
    [StringLength(500)]
    [Display(Name = "Название договора ТО")]
    public string ContractName { get; set; } = "";

    [StringLength(200)]
    [Display(Name = "Номер договора")]
    public string? ContractNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Договор действует с")]
    public DateTime? ContractValidFrom { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Договор действует до")]
    public DateTime? ContractValidUntil { get; set; }

    [StringLength(500)]
    [Display(Name = "Организация")]
    public string? Organization { get; set; }

    [StringLength(2000)]
    [Display(Name = "Примечание")]
    public string? Notes { get; set; }
}
