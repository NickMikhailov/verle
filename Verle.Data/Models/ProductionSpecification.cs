using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class ProductionSpecification
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Display(Name = "Производимая номенклатура")]
    public long NomenclaturaIdOutput { get; set; }

    [Display(Name = "Входной компонент")]
    public long NomenclaturaIdInput { get; set; }

    [Display(Name = "Количество компонента")]
    public decimal QuantityInput { get; set; }

    [Display(Name = "Количество результата")]
    public decimal QuantityOutput { get; set; }

    public Nomenclatura NomenclaturaOutput { get; set; } = null!;

    public Nomenclatura NomenclaturaInput { get; set; } = null!;
}