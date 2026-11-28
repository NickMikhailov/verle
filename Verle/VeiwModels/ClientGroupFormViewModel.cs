using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Verle.ViewModels;

public class ClientGroupFormViewModel
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;
}