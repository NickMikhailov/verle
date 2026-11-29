using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Sale
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    // Наш внутренний Id контрагента.
    public long CounterpartId { get; set; }

    // Код контрагента в 1С, сохранённый как источник.
    [Required]
    [StringLength(100)]
    public string CounterpartId1C { get; set; } = string.Empty;

    // Наименование контрагента именно из файла 1С.
    [Required]
    [StringLength(255)]
    public string CounterpartName1C { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "date")]
    [Display(Name = "Дата продажи")]
    public DateOnly Date { get; set; }

    [Required]
    [StringLength(500)]
    [Display(Name = "Документ")]
    public string Document { get; set; } = string.Empty;

    // Наш внутренний Id номенклатуры.
    public long NomenclaturaId { get; set; }

    // Код номенклатуры в 1С.
    [Required]
    [StringLength(100)]
    public string NomenclaturaId1C { get; set; } = string.Empty;

    // Наименование номенклатуры из файла 1С.
    [Required]
    [StringLength(255)]
    public string NomenclaturaName1C { get; set; } = string.Empty;

    [Column(TypeName = "double precision")]
    public double Quantity { get; set; }

    [Column(TypeName = "double precision")]
    public double Revenue { get; set; }

    [Column(TypeName = "double precision")]
    public double Cost { get; set; }

    [Column(TypeName = "double precision")]
    public double GrossProfit { get; set; }

    [Column(TypeName = "double precision")]
    public double Margin { get; set; }

    [ForeignKey(nameof(CounterpartId))]
    public Counterpart Counterpart { get; set; } = null!;

    [ForeignKey(nameof(NomenclaturaId))]
    public Nomenclatura Nomenclatura { get; set; } = null!;
}