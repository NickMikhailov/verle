using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Nomenclatura
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [Display(Name = "ID в 1С")]
    [StringLength(100)]
    public string Id1C { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите название")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    public long NomenclaturaClassId { get; set; }

    public NomenclaturaClass NomenclaturaClass { get; set; } = null!;

    public long? BrandId { get; set; }

    public Brand? Brand { get; set; } = null!;
}