using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class ClientGroup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название.")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов.")]
    [Display(Name = "Название")]
    public required string Name { get; set; }
}