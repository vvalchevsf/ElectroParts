namespace ElectroParts.Services.Core.Data.Part.Response
{
    public class GetPartCreateDataResponseData
    {
        public IReadOnlyCollection<PartTypeResponseData> PartTypes { get; set; } = null!;       

        public IReadOnlyCollection<ManufacturerResponseData> Manufacturers { get; set; } = null!;

    }

    public class PartTypeResponseData
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class ManufacturerResponseData
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

}
