using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class NomenclaturaClass
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название класса")]
    [StringLength(255, ErrorMessage = "Название не должно превышать 255 символов")]
    [Display(Name = "Название класса")]
    public string Name { get; set; } = string.Empty;

    public long? ParentId { get; set; }
    public NomenclaturaClass? Parent { get; set; }
    public ICollection<NomenclaturaClass> Children { get; set; } = new List<NomenclaturaClass>();
}