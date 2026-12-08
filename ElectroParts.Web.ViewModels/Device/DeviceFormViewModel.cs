
namespace ElectroParts.Web.ViewModels.Device
{
    using System.ComponentModel.DataAnnotations;
    using ElectroParts.Common.Constants;
    using Microsoft.AspNetCore.Mvc.Rendering;

    public class DeviceFormViewModel
    {
        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(
            EntityValidation.Device.NameMaxLength,
            MinimumLength = 2,
            ErrorMessage = "Името трябва да бъде между {2} и {1} символа.")]
        public string Name { get; set; } = null!;

        [StringLength(
            EntityValidation.Device.ModelMaxLength,
            ErrorMessage = "Моделът не може да надвишава {1} символа.")]
        public string? Model { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Избери тип на устройството.")]
        public int DeviceTypeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Избери производител.")]
        public int ManufacturerId { get; set; }

        [StringLength(
            EntityValidation.Device.DescriptionMaxLength,
            ErrorMessage = "Описанието не може да надвишава {1} символа.")]
        public string? Description { get; set; }

        public IEnumerable<SelectListItem> DeviceTypes { get; set; }    = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Manufacturers { get; set; }   = new List<SelectListItem>();

        public int Id { get; set; }
    }
}

