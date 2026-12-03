using ElectroParts.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace ElectroParts.Web.ViewModels.PartTypes
{
    public class PartTypesCreateInputViewModel
    {
        [Required]
        [StringLength(EntityValidation.PartType.NameMaxLength)]
        public string Name { get; set; } = null!;
    }
}
