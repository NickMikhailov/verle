using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class BrandUpdateDto
{
    [Required]
    public long Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public long GroupId { get; set; }
}
