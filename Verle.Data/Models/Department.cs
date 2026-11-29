using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Department
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public long ParentId { get; set; }

    [Required(ErrorMessage = "Введите название.")]
    [StringLength(255, ErrorMessage = "Название должно превышать 255 символов.")]
    [Display(Name = "Блок")]
    public string Name { get; set; } = string.Empty;
}