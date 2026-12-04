namespace ElectroParts.Core.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.DeviceType.Request;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using ElectroParts.Web.ViewModels.DeviceTypes;
    using ElectroParts.Services.Core.Data.Common;

    [Authorize]
    public class DeviceTypesController : Controller
    {
        private readonly IDeviceTypeService deviceTypeService;

        public DeviceTypesController(IDeviceTypeService deviceTypeService)
        {
            this.deviceTypeService = deviceTypeService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceTypesCreateInputViewModel request)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(request);
            }

            var added = await this.deviceTypeService.AddAsync(new AddDeviceTypeRequestData
                                                                        {
                                                                            Name = request.Name
                                                                        });

            if (added.Status != ServiceResponseStatus.Success)
            {
                this.ModelState.AddModelError(
                    nameof(request.Name),
                    "Вече съществува тип устройство с това име.");

                return this.View(request);
            }

            return this.RedirectToAction("Create", "Devices");
        }
    }
}

