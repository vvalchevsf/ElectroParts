namespace ElectroParts.Services.Core.Data.DeviceType.Request
{
    using static ElectroParts.Common.Constants.EntityValidation;
    using System.ComponentModel.DataAnnotations;

    public class AddDeviceTypeRequestData
    {
        [Required]
        [MinLength(DeviceType.NameMinLength, ErrorMessage = "Името трябва да бъде поне {1} символа.")]
        [MaxLength(DeviceType.NameMaxLength, ErrorMessage = "Името не може да надвишава {1} символа.")]
        public string Name { get; set; } = null!;
    }
}

