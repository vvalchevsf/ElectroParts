namespace ElectroParts.Services.Core.Data.Device.Request
{
    using System.ComponentModel.DataAnnotations;
    public class RemovePartFromDeviceRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът на устройство трябва да бъде положително число.")]
        public int DeviceId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът на част трябва да бъде положително число.")]
        public int PartId { get; set; }
    }
}
