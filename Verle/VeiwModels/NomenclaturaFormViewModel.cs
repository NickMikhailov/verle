using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Verle.ViewModels
{
    public class NomenclaturaFormViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        [StringLength(
            200,
            ErrorMessage = "Название не должно превышать 200 символов")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите ID в 1С")]
        [StringLength(
            100,
            ErrorMessage = "ID в 1С не должен превышать 100 символов")]
        [Display(Name = "ID в 1С")]
        public string Id1C { get; set; } = string.Empty;

        [Display(Name = "Класс номенклатуры")]
        [Range(
            1,
            long.MaxValue,
            ErrorMessage = "Выберите корректный класс")]
        public long? SelectedClassId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> ClassOptions { get; set; }
            = new List<SelectListItem>();
        
        [Display(Name = "Бренд")]
        public long? SelectedBrandId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandOptions { get; set; }
            = Array.Empty<SelectListItem>();
    }
}