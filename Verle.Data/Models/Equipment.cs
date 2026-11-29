using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Equipment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [Display(Name = "Наименование оборудования")]
    public string EquipmentName { get; set; } = string.Empty;

    [Display(Name = "Дата ввода в эксплуатацию")]
    public DateOnly CommissioningDate { get; set; }

    [Display(Name = "Максимальная производительность")]
    public double Capacity { get; set; }

    [Display(Name = "Единица измерения")]
    public long UnitId { get; set; }

    public Unit Unit { get; set; } = null!;
}