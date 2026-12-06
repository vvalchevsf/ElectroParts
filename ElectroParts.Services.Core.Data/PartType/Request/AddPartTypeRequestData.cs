namespace ElectroParts.Services.Core.Data.PartType.Request
{
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Common.Constants.EntityValidation;

    public class AddPartTypeRequestData
    {
        [Required]
        [MinLength(PartType.NameMinLength,ErrorMessage = "Името трябва да бъде поне {1} символа.")]
        [MaxLength(PartType.NameMaxLength, ErrorMessage = "Името не може да надвишава {1} символа.")]
        public string Name { get; set; } = null!;
    }
}

