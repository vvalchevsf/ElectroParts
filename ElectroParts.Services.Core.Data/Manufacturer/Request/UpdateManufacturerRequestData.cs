namespace ElectroParts.Services.Core.Data.Manufacturer.Request
{
    using System.ComponentModel.DataAnnotations;

    public class UpdateManufacturerRequestData:AddManufacturerRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }              
    }
}
