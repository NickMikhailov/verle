using System.ComponentModel.DataAnnotations;

namespace Verle.Api.DTO;

public class ClientUpdateDto
{
    [Required]
    public long Id { get; set; }

    [StringLength(255, ErrorMessage = "Наименование не должно превышать 255 символов.")]
    [Display(Name = "Наименование")]
    public string? Name { get; set; }
    
    public long? SalesChannelId { get; set; }

    public LegalUpdateDto? LegalData { get; set; }
}
