using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class ProductionOrderExecutionEvent
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public long OrderId { get; set; }

    // Всегда UTC.
    public DateTime OccurredAt { get; set; }

    public long ExecutionStatusId { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public ProductionOrder Order { get; set; } = null!;

    public ExecutionStatus ExecutionStatus { get; set; } = null!;
}