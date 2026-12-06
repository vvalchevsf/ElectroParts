namespace ElectroParts.Services.Core.Data.PartType.Request
{
    using static ElectroParts.Common.Constants.EntityValidation;
    using System.ComponentModel.DataAnnotations;
    public class UpdatePartTypeRequestData:AddPartTypeRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }
                
    }
}
