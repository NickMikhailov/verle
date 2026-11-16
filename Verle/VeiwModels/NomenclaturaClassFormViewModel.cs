using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Verle.ViewModels;

public class NomenclaturaClassFormViewModel
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Родительский класс")]
    public long? SelectedParentClassId { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> ParentOptions { get; set; }
        = Array.Empty<SelectListItem>();
}