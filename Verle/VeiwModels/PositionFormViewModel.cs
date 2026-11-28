using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Verle.ViewModels;

public class PositionFormViewModel
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Введите название должности.")]
    [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов.")]
    [Display(Name = "Должность")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите блок.")]
    [Range(1, long.MaxValue, ErrorMessage = "Выберите блок.")]
    [Display(Name = "Блок")]
    public long? DepartmentId { get; set; }

    [Required(ErrorMessage = "Выберите отдел.")]
    [Range(1, long.MaxValue, ErrorMessage = "Выберите отдел.")]
    [Display(Name = "Отдел")]
    public long? DivisionId { get; set; }

    [ValidateNever]
    public List<SelectListItem> DepartmentOptions { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> DivisionOptions { get; set; } = new();
}