namespace ElectroParts.Services.Core.Data.Part.Request
{
    using System.ComponentModel.DataAnnotations;
    using ElectroParts.Common.Constants;

    public class AddPartRequestData
    {
        [Required(ErrorMessage = "Името е задължително.")]
        [MinLength(EntityValidation.Part.NameMinLength, ErrorMessage = "Името трябва да бъде поне {1} символа.")]
        [MaxLength(EntityValidation.Part.NameMaxLength, ErrorMessage = "Името не може да надвишава {1} символа.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Избери тип на частта.")]
        [Range(1, int.MaxValue, ErrorMessage = "Избери валиден тип на частта.")]
        public int PartTypeId { get; set; }

        [Required(ErrorMessage = "Избери производител.")]
        [Range(1, int.MaxValue, ErrorMessage = "Избери валиден производител.")]
        public int ManufacturerId { get; set; }

        [MaxLength(
            EntityValidation.Part.ShortDescriptionMaxLength,
            ErrorMessage = "Краткото описание не може да надвишава {1} символа.")]
        public string? ShortDescription { get; set; }

        [MaxLength(
            EntityValidation.Part.DescriptionMaxLength,
            ErrorMessage = "Описанието не може да надвишава {1} символа.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Потребителското име е задължително.")]
        public string UserId { get; set; } = null!;
    }
}

