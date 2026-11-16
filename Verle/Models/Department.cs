using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class Department
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название блока.")]
    [StringLength(100, ErrorMessage = "Название блока не должно превышать 100 символов.")]
    [Display(Name = "Блок")]
    public string Name { get; set; } = string.Empty;
}