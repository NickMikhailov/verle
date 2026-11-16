using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class CounterpartCounterpartGroupLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CounterpartId { get; set; }

    public long CounterpartGroupId { get; set; }

    public Counterpart Counterpart { get; set; } = null!;

    public CounterpartGroup CounterpartGroup { get; set; } = null!;
}
