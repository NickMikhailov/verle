using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class UpdateLegalDto
{
    [Required]
    public long Id { get; set; }

    [StringLength(255, ErrorMessage = "Полное наименование не должно превышать 255 символов.")]
    [Display(Name = "Полное наименование")]
    public string? FullName { get; set; }

    [StringLength(255, ErrorMessage = "Краткое наименование не должно превышать 255 символов.")]
    [Display(Name = "Краткое наименование")]
    public string? ShortName { get; set; }

    [StringLength(12, ErrorMessage = "ИНН не должен превышать 12 символов.")]
    [Display(Name = "ИНН")]
    public string? INN { get; set; }

    [StringLength(100, ErrorMessage = "ID из 1С не должен превышать 100 символов.")]
    [Display(Name = "ID в 1С")]
    public string? Id1C { get; set; }
}
