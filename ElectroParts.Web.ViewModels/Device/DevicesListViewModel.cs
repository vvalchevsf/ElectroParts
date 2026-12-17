namespace ElectroParts.Web.ViewModels.Device
{
    using Microsoft.AspNetCore.Mvc.Rendering;

    public class DevicesListViewModel
    {
        public IEnumerable<DeviceListViewModel> Devices { get; set; }
            = new List<DeviceListViewModel>();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TakeEntries { get; set; }

        public int TotalEntries { get; set; }

        public string? SearchTerm { get; set; }

        public int DeviceTypeId { get; set; }

        public IEnumerable<SelectListItem> DeviceTypes { get; set; }
            = new List<SelectListItem>();
    }
}
