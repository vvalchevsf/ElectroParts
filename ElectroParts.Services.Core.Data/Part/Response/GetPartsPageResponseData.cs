namespace ElectroParts.Services.Core.Data.Part.Response
{
    public class GetPartsPageResponseData
    {
        public IEnumerable<GetPartResponseData> Parts { get; set; }
            = Array.Empty<GetPartResponseData>();

        public int TotalEntries { get; set; }
    }
}
