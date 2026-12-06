namespace ElectroParts.Services.Core.Data.Device.Request
{
    using System.ComponentModel.DataAnnotations;
    using ElectroParts.Common.Constants;

    public class AddDeviceRequestData
    {
        [Required(ErrorMessage = "Името е задължително.")]
        [MinLength(EntityValidation.Device.NameMinLength, ErrorMessage = "Името трябва да бъде поне {1} символа.")]
        [MaxLength(EntityValidation.Device.NameMaxLength, ErrorMessage = "Името не може да надвишава {1} символа.")]
        public string Name { get; set; } = null!;


        [MinLength(2, ErrorMessage = "Моделът трябва да бъде поне {1} символа.")]
        [MaxLength(EntityValidation.Device.ModelMaxLength, ErrorMessage = "Моделът не може да надвишава {1} символа.")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "Избери тип на устройството.")]
        [Range(1, int.MaxValue, ErrorMessage = "Избери валиден тип на устройството.")]
        public int DeviceTypeId { get; set; }

        [Required(ErrorMessage = "Избери производител.")]
        [Range(1, int.MaxValue, ErrorMessage = "Избери валиден производител.")]
        public int ManufacturerId { get; set; }

        [MaxLength(EntityValidation.Device.DescriptionMaxLength,
            ErrorMessage = "Описанието не може да надвишава {1} символа.")]
        public string? Description { get; set; }
    }
}

