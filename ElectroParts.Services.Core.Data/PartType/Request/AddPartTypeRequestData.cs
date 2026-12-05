namespace ElectroParts.Services.Core.Data.PartType.Request
{
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Common.Constants.EntityValidation;

    public class AddPartTypeRequestData
    {
        [Required]
        [MinLength(PartType.NameMinLength)]
        [MaxLength(PartType.NameMaxLength)]
        public string Name { get; set; } = null!;
    }
}

