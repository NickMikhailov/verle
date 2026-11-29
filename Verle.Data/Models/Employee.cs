using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Verle.Data.Models;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Фамилия")]
    public string Surname { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Отчество")]
    public string? Patronymic { get; set; }

    [Display(Name = "Дата приёма на работу")]
    public DateOnly HireDate { get; set; }

    [Display(Name = "Должность")]
    public long PositionId { get; set; }

    public Department Department { get; set; } = null!;
    public long DepartmentId { get; set; }

    public Position Position { get; set; } = null!;
}