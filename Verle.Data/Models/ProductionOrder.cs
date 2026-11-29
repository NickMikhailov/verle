using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class ProductionOrder
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Display(Name = "ID заказа в 1С")]
    public string? Id1C { get; set; }

    [Display(Name = "Дата заказа")]
    public DateOnly? OrderDate { get; set; }

    [Display(Name = "Номенклатура")]
    public long? NomenclaturaId { get; set; }

    public Nomenclatura? Nomenclatura { get; set; }

    [Display(Name = "Смена")]
    public long? ShiftId { get; set; }

    public Shift? Shift { get; set; }

    [Display(Name = "Оборудование")]
    public long? EquipmentId { get; set; }

    public Equipment? Equipment { get; set; }

    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }

    [Display(Name = "План")]
    public decimal? Plan { get; set; }

    public ProductionOrderExecution? Execution { get; set; }

    // Этап обработки заказа.
    // Не является состоянием работы оборудования.
    public long StatusId { get; set; } = 1;

    public OrderStatus Status { get; set; } = null!;
}