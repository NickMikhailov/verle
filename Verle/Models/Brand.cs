using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class Brand
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(255)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    public long BrandGroupId { get; set; }

    public BrandGroup BrandGroup { get; set; } = null!;
}