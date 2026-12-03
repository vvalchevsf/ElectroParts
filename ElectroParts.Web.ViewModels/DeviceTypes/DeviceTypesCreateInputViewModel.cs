using ElectroParts.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace ElectroParts.Web.ViewModels.DeviceTypes
{
    public class DeviceTypesCreateInputViewModel
    {
        [Required]
        [StringLength(EntityValidation.DeviceType.NameMaxLength)]
        public string Name { get; set; } = null!;
    }
}
