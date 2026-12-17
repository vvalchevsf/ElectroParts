namespace ElectroParts.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Web.ViewModels.Device;
    using ElectroParts.Web.ViewModels.Part;
    using ElectroParts.Web.ViewModels.Part.Select;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using static ElectroParts.Common.ApplicationConstants;

    public class PartsController : Controller
    {
        private readonly IPartService partService;
        private readonly IManufacturerService manufacturerService;
        private readonly IPartTypeService partTypeService;

        public PartsController( IPartService partService,
                                IManufacturerService manufacturerService,
                               IPartTypeService partTypeService)
        {
            this.partService = partService;
            this.manufacturerService = manufacturerService;
            this.partTypeService = partTypeService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(
            int page = DefaultPageNumber,
            string? searchTerm = null,
            int partTypeId = 0)
        {
            var requestData = new GetPartsRequestData
            {
                Page = page,
                TakeEntries = DefaultTakeEntries,
                SearchTerm = searchTerm,
                PartTypeId = partTypeId
            };

            var partsResponse = await this.partService.GetAllByPageAsync(requestData);

            if (partsResponse.Status == ServiceResponseStatus.InvalidInput)
            {
                int totalEntries = partsResponse.Data?.TotalEntries ?? 0;

                int lastPage = (int)Math.Ceiling(
                    (double)totalEntries / requestData.TakeEntries);

                return RedirectToAction(nameof(Index), new
                {
                    page = lastPage,
                    searchTerm,
                    partTypeId
                });
            }

            if (partsResponse.Status != ServiceResponseStatus.Success &&
                partsResponse.Status != ServiceResponseStatus.NotEntries)
            {
                TempData["ErrorMessage"] =
                    "Възникна грешка при зареждането на частите.";

                return RedirectToAction(nameof(Index), new
                {
                    page = DefaultPageNumber,
                    searchTerm,
                    partTypeId
                });
            }

            var partTypesResponse = await this.partTypeService.GetAllAsync();

            var model = new PartsListViewModel
            {
                SearchTerm = searchTerm,
                CurrentPage = page,
                TakeEntries = requestData.TakeEntries,
                TotalEntries = partsResponse.Data?.TotalEntries ?? 0,
                TotalPages = (int)Math.Ceiling(
                    (double)(partsResponse.Data?.TotalEntries ?? 0) / requestData.TakeEntries),

                Parts = partsResponse.Data?.Parts.Select(p => new PartListViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    PartTypeName = p.PartTypeName,
                    ManufacturerId = p.ManufacturerId,
                    ManufacturerName = p.ManufacturerName,
                    ShortDescription = p.ShortDescription
                }).ToList() ?? new List<PartListViewModel>(),

                PartTypeId = partTypeId,

                PartTypes = partTypesResponse.Data.Select(pt => new SelectListItem
                {
                    Value = pt.Id.ToString(),
                    Text = pt.Name
                }).ToList()
            };

            return View(model);
        }


        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var part = await this.partService.GetDetailsAsync(id);

            if (part == null)
            {
                return this.NotFound();
            }

            var model = new PartDetailsViewModel
            {
                Id = part.Data.Id,
                Name = part.Data.Name,
                PartTypeName = part.Data.PartTypeName,
                ManufacturerId = part.Data.ManufacturerId,
                ManufacturerName = part.Data.ManufacturerName,
                ShortDescription = part.Data.ShortDescription,
                Description = part.Data.Description,
                CreatedOn = part.Data.CreatedOn,
                Devices = part.Data.Devices.Select(d => new DeviceReferenceViewModel
                {
                    Id = d.Id,
                    Name = d.Name
                })
            };

            return this.View(model);
        }

        [Authorize]
        public async Task<IActionResult> Create()
        {
            await GetPartFormOutputModelAsync();
            return View();
        }

        private async Task GetPartFormOutputModelAsync()
        {
            var responseData = await this.partService.GetPartCreateDataAsync();
            
            ViewBag.PartTypes = responseData.Data.PartTypes.Select(pt => new PartTypeSelectViewModel
                                                    {
                                                            Id = pt.Id,
                                                            Name = pt.Name
                                                    }).ToList();
            ViewBag.Manufacturers = responseData.Data.Manufacturers.Select(m => new ManufacturerSelectViewModel
                                                    {
                                                            Id = m.Id,
                                                            Name     = m.Name
                                                    }).ToList();                       
            
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartFormInputModel requestData)
        {
            if (!ModelState.IsValid)
            {
                await GetPartFormOutputModelAsync();
                return View(requestData);
            }

            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            await this.partService.AddAsync(new AddPartRequestData()
            { 
                Name = requestData.Name, 
                PartTypeId = requestData.PartTypeId, 
                ManufacturerId = requestData.ManufacturerId, 
                ShortDescription = requestData.ShortDescription,
                Description = requestData.Description,                
                },userId);

            return RedirectToAction(nameof(Index));
        }




    }
}
