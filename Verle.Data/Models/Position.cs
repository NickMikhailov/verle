using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Position
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название должности.")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов.")]
    [Display(Name = "Должность")]
    public string Name { get; set; } = string.Empty;
}