namespace ElectroParts.Services.Core.Data.DeviceType.Request
{
    using System.ComponentModel.DataAnnotations;
    public class UpdateDeviceTypeRequestData: AddDeviceTypeRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }
                
    }
}
