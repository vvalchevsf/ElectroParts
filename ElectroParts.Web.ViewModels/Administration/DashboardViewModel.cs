namespace ElectroParts.Web.ViewModels.Administration
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalAdministrators { get; set; }
        public int TotalRegularUsers { get; set; }

        public int TotalDevices { get; set; }
        public int TotalParts { get; set; }
        public int TotalManufacturers { get; set; }

        public int TotalDeviceTypes { get; set; }
        public int TotalPartTypes { get; set; }
    }
}
