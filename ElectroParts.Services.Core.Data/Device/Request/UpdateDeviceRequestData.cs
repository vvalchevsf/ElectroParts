using System.ComponentModel.DataAnnotations;

namespace ElectroParts.Services.Core.Data.Device.Request
{

    public class UpdateDeviceRequestData : AddDeviceRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }
    }
}

