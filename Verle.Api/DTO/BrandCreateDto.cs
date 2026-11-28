using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class BrandCreateDto
{
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public long GroupId { get; set; }
}
