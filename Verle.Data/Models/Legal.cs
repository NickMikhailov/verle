using System.ComponentModel.DataAnnotations;

namespace Verle.Data.Models;

public class Legal
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название.")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов.")]
    [Display(Name = "Название")]
    public required string FullName { get; set; }

    public string? ShortName { get; set; }
}
