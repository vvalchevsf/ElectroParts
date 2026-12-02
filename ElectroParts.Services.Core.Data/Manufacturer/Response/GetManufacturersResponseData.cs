namespace ElectroParts.Services.Core.Data.Manufacturer.Response
{
    public class GetManufacturersResponseData
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        public string? Url { get; set; }
    }
}
