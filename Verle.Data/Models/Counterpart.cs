using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Counterpart
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [StringLength(12, ErrorMessage = "ИНН не должен превышать 12 символов.")]
    [Display(Name = "ИНН")]
    public string? INN { get; set; }
}