using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Unit
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название единицы измерения.")]
    [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов.")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;
}