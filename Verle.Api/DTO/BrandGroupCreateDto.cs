using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class BrandGroupCreateDto
{
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
}
