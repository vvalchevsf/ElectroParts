namespace ElectroParts.Services.Core.Data.PartType.Request
{
    using static ElectroParts.Common.Constants.EntityValidation;
    using System.ComponentModel.DataAnnotations;
    public class UpdatePartTypeRequestData
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required]
        [MinLength(PartType.NameMinLength)]
        [MaxLength(PartType.NameMaxLength)]
        public string Name { get; set; } = null!;
    }
}
