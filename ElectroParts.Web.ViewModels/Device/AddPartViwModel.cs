namespace ElectroParts.Web.ViewModels.Device
{
    public class AddPartViewModel
    {
        public int DeviceId { get; set; }

        public string DeviceName { get; set; } = null!;

        public IEnumerable<PartSelectViewModel> AvailableParts { get; set; }
            = new List<PartSelectViewModel>();
    }

    public class PartSelectViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}