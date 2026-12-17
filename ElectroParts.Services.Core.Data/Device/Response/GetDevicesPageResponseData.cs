namespace ElectroParts.Services.Core.Data.Device.Response
{
    public class GetDevicesPageResponseData
    {
        public IEnumerable<GetDeviceResponseData> Devices { get; set; }
            = Array.Empty<GetDeviceResponseData>();

        public int TotalEntries { get; set; }
    }
}
