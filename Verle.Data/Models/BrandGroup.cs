using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class BrandGroup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название группы брендов.")]
    [StringLength(255, ErrorMessage = "Название группы не должно превышать 255 символов.")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;
}