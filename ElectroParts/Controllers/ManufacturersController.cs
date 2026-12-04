namespace ElectroParts.Controllers
{
    using ElectroParts.Common;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using ElectroParts.Web.ViewModels.Manufacturers;
    using ElectroParts.Services.Core.Data.Common;

    public class ManufacturersController : Controller
    {
        private readonly IManufacturerService manufacturerService;

        public ManufacturersController(
            IManufacturerService manufacturerService)
        {
            this.manufacturerService = manufacturerService;
        }

        public async Task<IActionResult> Index()
        {
            var requestData = new GetManufacturersRequestData
            {
                SkipEntries = ApplicationConstants.DefaultSkipEntries,
                TakeEntries = ApplicationConstants.DefaultTakeEntries
            };

            IReadOnlyCollection<ManufacturersGetAllViewModel> manufacturers = (await manufacturerService.GetAllAsync(requestData)).Data
                                .Select(m => new ManufacturersGetAllViewModel
                                {
                                    Name = m.Name,
                                    Address = m.Address,
                                    Url = m.Url
                                })
                                .ToList();

            return View(manufacturers);
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddManufacturerRequestData requestData)
        {
            if (!ModelState.IsValid)
            {
                return View(requestData);
            }

            await manufacturerService.AddAsync(new AddManufacturerRequestData
                                                    {
                                                        Name = requestData.Name,
                                                        Address = requestData.Address,
                                                        Url = requestData.Url
                                                    });

            return RedirectToAction(nameof(Index));
        }

    }
}