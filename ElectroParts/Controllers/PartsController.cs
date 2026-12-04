namespace ElectroParts.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Web.ViewModels.Device;
    using ElectroParts.Web.ViewModels.Part;
    using ElectroParts.Web.ViewModels.Part.Select;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;   
    using ElectroParts.Services.Core.Data.Common;    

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

        public async Task<IActionResult> Index()
        {
            var requestData = new GetPartsRequestData
            {
                SkipEntries = 0,
                TakeEntries = 10
            };

            var parts = await this.partService.GetAllAsync(requestData);

            IReadOnlyCollection<PartListViewModel> model = parts.Data
                .Select(p => new PartListViewModel
                        {
                            Id = p.Id,
                            Name = p.Name,
                            PartTypeName = p.PartTypeName,
                            ManufacturerId = p.ManufacturerId,
                            ManufacturerName = p.ManufacturerName,
                            ShortDescription = p.ShortDescription
                        }).ToArray();

            return this.View(model);
        }

        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var requestData = new GetPartDetailsRequestData
            {
                Id = id
            };

            var part = await this.partService.GetDetailsAsync(requestData);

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

            //return new PartFormOutputViewModel
            //{
            //    PartTypes = responseData.PartTypes.Select(pt =>
            //        new PartTypeSelectViewModel
            //        {
            //            Id = pt.Id,
            //            Name = pt.Name
            //        }).ToArray(),

            //    Manufacturers = responseData.Manufacturers.Select(m =>
            //        new ManufacturerSelectViewModel
            //        {
            //            Id = m.Id,
            //            Name = m.Name
            //        }).ToArray()
            //};
            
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
                UserId=userId
                });

            return RedirectToAction(nameof(Index));
        }




    }
}
