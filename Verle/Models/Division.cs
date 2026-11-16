using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class Division
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название отдела.")]
    [StringLength(100, ErrorMessage = "Название отдела не должно превышать 100 символов.")]
    [Display(Name = "Отдел")]
    public string Name { get; set; } = string.Empty;

    [Range(1, long.MaxValue, ErrorMessage = "Выберите блок.")]
    [Display(Name = "Блок")]
    public long DepartmentId { get; set; }

    public Department? Department { get; set; }
}