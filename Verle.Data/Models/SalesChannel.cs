using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class SalesChannel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов.")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    public long? ParentId { get; set; }
    public SalesChannel? Parent { get; set; }
}