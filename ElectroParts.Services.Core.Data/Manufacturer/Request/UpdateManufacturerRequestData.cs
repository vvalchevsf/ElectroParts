namespace ElectroParts.Services.Core.Data.Manufacturer.Request
{
    using ElectroParts.Common.Constants;
    using System.ComponentModel.DataAnnotations;

    public class UpdateManufacturerRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Полето „Име“ е задължително.")]
        [MinLength(EntityValidation.Manufacturer.NameMinLength, ErrorMessage = "Името трябва да бъде поне {1} символа.")]
        [MaxLength(EntityValidation.Manufacturer.NameMaxLength, ErrorMessage = "Името не може да надвишава {1} символа.")]
        public string Name { get; set; } = null!;

        [MaxLength(EntityValidation.Manufacturer.AddressMaxLength, ErrorMessage = "Адресът не може да надвишава {1} символа.")]
        public string? Address { get; set; }

        [MaxLength(EntityValidation.Manufacturer.UrlMaxLength, ErrorMessage = "Уебсайтът не може да надвишава {1} символа.")]
        [Url(ErrorMessage = "Въведи валиден адрес на уебсайт.")]
        public string? Url { get; set; }
    }
}
