namespace ElectroParts.Controllers
{
    using ElectroParts.Common;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Device.Request;    
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Web.ViewModels.Device;
    using ElectroParts.Web.ViewModels.Part;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Common;

    public class DevicesController : BaseController
    {
        private readonly IDeviceService deviceService;
        private readonly IManufacturerService manufacturerService;
        private readonly IDeviceTypeService deviceTypeService;
        private readonly IPartService partService;

        public DevicesController(  IDeviceService deviceService,
                                   IManufacturerService manufacturerService,
                                   IDeviceTypeService deviceTypeService,
                                   IPartService partService)
        {
            this.deviceService = deviceService;
            this.manufacturerService = manufacturerService;
            this.deviceTypeService = deviceTypeService;
            this.partService = partService;
        }


        public async Task<IActionResult> Index()
        {
            var requestData = new GetDevicesRequestData
            {
                SkipEntries = ApplicationConstants.DefaultSkipEntries,
                TakeEntries = ApplicationConstants.DefaultTakeEntries
            };

            var devices = await deviceService.GetAllAsync(requestData);

            var model = devices.Data.Select(d => new DeviceListViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Model = d.Model,
                DeviceTypeName = d.DeviceTypeName,
                ManufacturerId = d.ManufacturerId,
                ManufacturerName = d.ManufacturerName
            }).ToList();

            return View(model);
        }

               
        [Authorize]
        public async Task<IActionResult> Create()
        {
            await LoadCreateViewDataAsync();
            return View();
        }

        private async Task LoadCreateViewDataAsync()
        {
            var manufacturers = await this.manufacturerService.GetAllAsync(
                new GetManufacturersRequestData
                {
                    SkipEntries = 0,
                    TakeEntries = 1000
                });

            var deviceTypes = await this.deviceTypeService.GetAllAsync();

            ViewBag.Manufacturers = manufacturers;
            ViewBag.DeviceTypes = deviceTypes;
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceFormViewModel requestViewData)
        {
            if (!ModelState.IsValid) 
            {
                await LoadCreateViewDataAsync();
                return View(requestViewData);
            }

            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
           
            AddDeviceRequestData requestData = new AddDeviceRequestData
            {
                Name = requestViewData.Name,
                Model = requestViewData.Model,
                DeviceTypeId = requestViewData.DeviceTypeId,
                ManufacturerId = requestViewData.ManufacturerId,
                Description = requestViewData.Description
            };

            await this.deviceService.AddAsync(requestData, userId);

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var device = await this.deviceService.GetDetailsAsync(
                new GetDeviceDetailsRequestData
                {
                    Id = id
                });

            if (device == null)
            {
                return NotFound();
            }

            await LoadCreateViewDataAsync();

            var model = new DeviceFormViewModel
            {
                Name = device.Data.Name,
                Model = device.Data.Model,
                DeviceTypeId = device.Data.DeviceTypeId,
                ManufacturerId = device.Data.ManufacturerId,
                Description = device.Data.Description
            };
            ViewBag.DeviceId = id;
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( int id,
                                                DeviceFormViewModel requestViewData)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateViewDataAsync();
                ViewBag.DeviceId = id;
                return View(requestViewData);
            }
            
            UpdateDeviceRequestData requestData = new UpdateDeviceRequestData
            {
                Name = requestViewData.Name,
                Model = requestViewData.Model,
                DeviceTypeId = requestViewData.DeviceTypeId,
                ManufacturerId = requestViewData.ManufacturerId,
                Description = requestViewData.Description
            };

            var updated = await this.deviceService.UpdateAsync(id, requestData);

            if (updated.Status != ServiceResponseStatus.Success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var device = await this.deviceService.GetDetailsAsync(
                new GetDeviceDetailsRequestData { Id = id });

            if (device == null)
            {
                return NotFound();
            }

            var model = new DeviceDetailsViewModel
            {
                Id = device.Data.Id,
                Name = device.Data.Name,
                Model = device.Data.Model,
                DeviceTypeName = device.Data.DeviceTypeName,
                ManufacturerId = device.Data.ManufacturerId,
                ManufacturerName = device.Data.ManufacturerName,
                Description = device.Data.Description,
                CreatedOn = device.Data.CreatedOn,
                Parts = device.Data.Parts.Select(p =>
                    new PartReferenceViewModel { Id = p.Id, Name = p.Name })
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await this.deviceService.DeleteAsync(id);

            if (deleted.Status != ServiceResponseStatus.Success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> AddPart(int id)
        {
            var device = await this.deviceService.GetDetailsAsync(
                new GetDeviceDetailsRequestData { Id = id });

            if (device == null)
            {
                return NotFound();
            }

            var parts = await this.partService.GetAllAsync(
                new GetPartsRequestData
                {
                    SkipEntries = 0,
                    TakeEntries = 1000
                });

            var linkedPartIds = device.Data.Parts.Select(p => p.Id).ToHashSet();

            var model = new AddPartViewModel
            {
                DeviceId = device.Data.Id,
                DeviceName = device.Data.Name,
                AvailableParts = parts.Data
                    .Where(p => !linkedPartIds.Contains(p.Id))
                    .Select(p => new PartSelectViewModel
                    {
                        Id = p.Id,
                        Name = p.Name
                    })
                    .ToList()
            };
            
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPart(int id, int partId)
        {
            var added = await this.deviceService.AddPartAsync(id, partId);

            if (added.Status != ServiceResponseStatus.Success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePart(int id, int partId)
        {
            var removed = await this.deviceService.RemovePartAsync(id, partId);

            if (removed.Status != ServiceResponseStatus.Success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id });
        }


        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var requestData = new GetDeviceDetailsRequestData
            {
                Id = id
            };

            var device = await deviceService.GetDetailsAsync(requestData);

            if (device == null)
            {
                return NotFound();
            }

            var model = new DeviceDetailsViewModel
            {
                Id = device.Data.Id,
                Name = device.Data.Name,
                Model = device.Data.Model,
                DeviceTypeName = device.Data.DeviceTypeName,
                ManufacturerId = device.Data.ManufacturerId,
                ManufacturerName = device.Data.ManufacturerName,
                Description = device.Data.Description,
                CreatedOn = device.Data.CreatedOn,
                Parts = device.Data.Parts.Select(p => new PartReferenceViewModel
                {
                    Id = p.Id,
                    Name = p.Name
                })
            };

            return View(model);
        }
    }
}


