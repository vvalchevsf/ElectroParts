namespace ElectroParts.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Common.Request;
    using ElectroParts.Services.Core.Data.Device.Request;    
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Web.ViewModels.Device;
    using ElectroParts.Web.ViewModels.Part;    
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using static ElectroParts.Common.ApplicationConstants;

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


        [HttpGet]
        public async Task<IActionResult> Index(int page = DefaultPageNumber,string? searchTerm = null,int deviceTypeId = 0)
        {
           var requestData = new GetDevicesRequestData
            {
                Page = page,
                TakeEntries = DefaultTakeEntries,
                SearchTerm = searchTerm,
                DeviceTypeId = deviceTypeId
            };

            var devicesResponse = await this.deviceService.GetAllByPageAsync(requestData);
           
            if (devicesResponse.Status == ServiceResponseStatus.InvalidInput)
            {
                int totalEntries = devicesResponse.Data?.TotalEntries ?? 0;

                int lastPage = (int)Math.Ceiling(
                    (double)totalEntries / requestData.TakeEntries);

                return RedirectToAction(nameof(Index), new
                {
                    page = lastPage,
                    searchTerm,
                    deviceTypeId
                });
            }

            if (devicesResponse.Status != ServiceResponseStatus.Success &&
                devicesResponse.Status != ServiceResponseStatus.NotEntries)
            {
                TempData["ErrorMessage"] =
                    "Възникна грешка при зареждането на устройствата.";

                return RedirectToAction(nameof(Index), new
                {
                    page = DefaultPageNumber,
                    searchTerm,
                    deviceTypeId
                });
            }

            var deviceTypesResponse = await this.deviceTypeService.GetAllAsync();

            var model = new DevicesListViewModel
            {
                SearchTerm = searchTerm,
                CurrentPage = page,
                TakeEntries = requestData.TakeEntries,
                TotalEntries = devicesResponse.Data?.TotalEntries ?? 0,
                TotalPages = (int)Math.Ceiling(
                    (double)(devicesResponse.Data?.TotalEntries ?? 0) / requestData.TakeEntries),

                Devices = devicesResponse.Data?.Devices.Select(d => new DeviceListViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Model = d.Model,
                    DeviceTypeName = d.DeviceTypeName,
                    ManufacturerId = d.ManufacturerId,
                    ManufacturerName = d.ManufacturerName
                }).ToList() ?? new List<DeviceListViewModel>(),

                DeviceTypeId = deviceTypeId,

                DeviceTypes = deviceTypesResponse.Data.Select(dt => new SelectListItem                                    {
                                                                    Value = dt.Id.ToString(),
                                                                    Text = dt.Name
                                                                }).ToList()
            };

            return View(model);
        }


        [Authorize]
        public async Task<IActionResult> Create()
        {
            var model = new DeviceFormViewModel();

            await LoadCreateViewDataAsync(model);

            return View(model);
        }

        private async Task LoadCreateViewDataAsync(DeviceFormViewModel model)
        {
            var manufacturers = await this.manufacturerService.GetAllAsync();
            var deviceTypes = await this.deviceTypeService.GetAllAsync();

            model.Manufacturers = manufacturers.Data
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.Name
                });

            model.DeviceTypes = deviceTypes.Data
                .Select(dt => new SelectListItem
                {
                    Value = dt.Id.ToString(),
                    Text = dt.Name
                });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceFormViewModel requestViewData)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateViewDataAsync(requestViewData);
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
            var device = await this.deviceService.GetDetailsAsync(id);

            if (device.Data == null)
            {
                return NotFound();
            }

            var model = new DeviceFormViewModel
            {
                Id = device.Data.Id,
                Name = device.Data.Name,
                Model = device.Data.Model,
                DeviceTypeId = device.Data.DeviceTypeId,
                ManufacturerId = device.Data.ManufacturerId,
                Description = device.Data.Description
            };

            await LoadCreateViewDataAsync(model);

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeviceFormViewModel requestViewData)
        {
            
            if (!ModelState.IsValid)
            {
                await LoadCreateViewDataAsync(requestViewData);
                return View(requestViewData);
            }

            
            var requestData = new UpdateDeviceRequestData
            {
                Id = id,
                Name = requestViewData.Name,
                Model = requestViewData.Model,
                DeviceTypeId = requestViewData.DeviceTypeId,
                ManufacturerId = requestViewData.ManufacturerId,
                Description = requestViewData.Description
            };

            var updated = await this.deviceService.UpdateAsync(requestData);
           
            if (updated.Status != ServiceResponseStatus.Success)
            {
                ModelState.AddModelError(string.Empty, "Възникна грешка при редактирането на устройството.");
                await LoadCreateViewDataAsync(requestViewData);
                return View(requestViewData);
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var device = await this.deviceService.GetDetailsAsync(
                id);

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
            var deleted = await this.deviceService.RemoveAsync(id);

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
               id );

            if (device == null)
            {
                return NotFound();
            }

            var parts = await this.partService.GetAllByPageAsync(
                new GetPartsRequestData
                { 
                    Page=DefaultPageNumber,
                    TakeEntries= MaxTakeEntriesPerPage


                });

            var linkedPartIds = device.Data.Parts.Select(p => p.Id).ToHashSet();

            var model = new AddPartViewModel
            {
                DeviceId = device.Data.Id,
                DeviceName = device.Data.Name,
                AvailableParts = parts.Data.Parts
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
            var added = await this.deviceService.AddPartToDeviceAsync(new AddPartToDeviceRequestData() {DeviceId= id,PartId = partId });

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
            var removed = await this.deviceService.RemovePartFromDeviceAsync(new RemovePartFromDeviceRequestData() { DeviceId = id, PartId = partId });
            
            if (removed.Status != ServiceResponseStatus.Success)
            {
                TempData["ErrorMessage"] = "Възникна грешка при премахването на частта от устройството.";               
            }
            else
            {
                TempData["SuccessMessage"] = "Частта е премахната успешно от устройството.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }


        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var requestData = id;
            

            var device = await deviceService.GetDetailsAsync(requestData);

            if (device== null||device.Data == null)
            {
                return NotFound($"Eroor code {device?.Status}");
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


