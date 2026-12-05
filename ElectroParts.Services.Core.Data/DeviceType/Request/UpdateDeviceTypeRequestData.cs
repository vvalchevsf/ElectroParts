namespace ElectroParts.Services.Core.Data.DeviceType.Request
{
    using static ElectroParts.Common.Constants.EntityValidation;
    using System.ComponentModel.DataAnnotations;
    public class UpdateDeviceTypeRequestData
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required]
        [MinLength(DeviceType.NameMinLength)]
        [MaxLength(DeviceType.NameMaxLength)]
        public string Name { get; set; } = null!;
    }
}
