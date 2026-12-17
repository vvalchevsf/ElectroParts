namespace ElectroParts.Areas.Administration.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Web.ViewModels.Administration;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Area("Administration")]
    [Authorize(Roles = "Administrator")]
    public class DashboardController : Controller
    {
        private readonly IUsersService usersService;
        private readonly IDeviceService deviceService;
        private readonly IPartService partService;
        private readonly IManufacturerService manufacturerService;
        private readonly IDeviceTypeService deviceTypeService;
        private readonly IPartTypeService partTypeService;
        
        public DashboardController(IUsersService usersService,
                                   IDeviceService deviceService,
                                   IPartService partService,
                                   IManufacturerService manufacturerService,
                                   IDeviceTypeService deviceTypeService,
                                   IPartTypeService partTypeService)
        {
            this.usersService = usersService;
            this.deviceService= deviceService;
            this.partService= partService;
            this.manufacturerService= manufacturerService;
            this.deviceTypeService = deviceTypeService;
            this.partTypeService = partTypeService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usersCount = await this.usersService.GetEntriesCountAsync();
            var usersByRole = await this.usersService.GetUsersRoleCountsAsync();
            var devicesCount = await this.deviceService.GetEntriesCountAsync();
            var partsCount = await this.partService.GetEntriesCountAsync();
            var manufacturersCount = await this.manufacturerService.GetEntriesCountAsync();
            var deviceTypesCount = await this.deviceTypeService.GetEntriesCountAsync();
            var partTypesCount = await this.partTypeService.GetEntriesCountAsync();

            if (usersCount.Status != ServiceResponseStatus.Success ||
                usersByRole.Status != ServiceResponseStatus.Success ||
                devicesCount.Status != ServiceResponseStatus.Success ||
                partsCount.Status != ServiceResponseStatus.Success ||
                manufacturersCount.Status != ServiceResponseStatus.Success ||
                deviceTypesCount.Status != ServiceResponseStatus.Success ||
                partTypesCount.Status != ServiceResponseStatus.Success)
            {
                TempData["ErrorMessage"] = "Възникна грешка при зареждането на статистиката.";
                return View(new DashboardViewModel());
            }

            DashboardViewModel viewModel = new()
            {
                TotalUsers = usersCount.Data,
                TotalAdministrators = usersByRole.Data!.Administrators,
                TotalRegularUsers = usersByRole.Data.RegularUsers,
                TotalDevices = devicesCount.Data,
                TotalParts = partsCount.Data,
                TotalManufacturers = manufacturersCount.Data,
                TotalDeviceTypes = deviceTypesCount.Data,
                TotalPartTypes = partTypesCount.Data
            };

            return View(viewModel);
        }
    }
}
