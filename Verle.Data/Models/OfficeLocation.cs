using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class OfficeLocation
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Локация офиса")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Локация")]
    public string ShortName { get; set; } = string.Empty;
}