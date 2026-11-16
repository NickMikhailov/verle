using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class CounterpartGroup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название группы контрагентов.")]
    [StringLength(255, ErrorMessage = "Название группы не должно превышать 255 символов.")]
    [Display(Name = "Название группы")]
    public string Name { get; set; } = string.Empty;

    public ICollection<CounterpartCounterpartGroupLink> CounterpartLinks { get; set; }
        = new List<CounterpartCounterpartGroupLink>();

    public CounterpartGroupSalesChannelLink? SalesChannelLink { get; set; }
}