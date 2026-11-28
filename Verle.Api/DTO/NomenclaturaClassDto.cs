using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class NomenclaturaClassDto
{
    [Required]
    public long Id { get; set; }

    public long? ParentId { get; set; }

    [Required(ErrorMessage = "Введите название класса")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов")]
    [Display(Name = "Название")]
    public required string Name { get; set; }
}
