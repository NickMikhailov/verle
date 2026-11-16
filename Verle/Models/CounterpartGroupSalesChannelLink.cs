using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Models;

public class CounterpartGroupSalesChannelLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CounterpartGroupId { get; set; }

    public long SalesChannelId { get; set; }

    public CounterpartGroup CounterpartGroup { get; set; } = null!;

    public SalesChannel SalesChannel { get; set; } = null!;
}