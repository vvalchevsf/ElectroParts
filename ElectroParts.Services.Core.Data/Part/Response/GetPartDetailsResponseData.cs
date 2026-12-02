namespace ElectroParts.Services.Core.Data.Part.Response
{
    using ElectroParts.Services.Core.Data.Device.Response;

    public class GetPartDetailsResponseData : GetPartsResponseData
    {
        public string? Description { get; set; }

        public DateTime CreatedOn { get; set; }

        public IEnumerable<DeviceReferenceResponseData> Devices { get; set; } = [];
    }
}
