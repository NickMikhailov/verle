using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class ProductionOrderExecution
{
    // Одновременно первичный ключ и ссылка на заказ.
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long OrderId { get; set; }

    public decimal Actual { get; set; }

    public string? Comment { get; set; }

    public ProductionOrder Order { get; set; } = null!;
}