namespace ElectroParts.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.PartType.Request;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using ElectroParts.Web.ViewModels.PartTypes;
    using ElectroParts.Services.Core.Data.Common;

    [Authorize]
    public class PartTypesController : Controller
    {
        private readonly IPartTypeService partTypeService;

        public PartTypesController(IPartTypeService partTypeService)
        {
            this.partTypeService = partTypeService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartTypesCreateInputViewModel request)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(request);
            }

            var added = await this.partTypeService.AddAsync(new AddPartTypeRequestData
                                                                        {
                                                                            Name = request.Name
                                                                        });

            if (added.Status == ServiceResponseStatus.DuplicateRecord)
            {
                this.ModelState.AddModelError(
                    nameof(request.Name),
                    "Вече съществува тип част с това име.");

                return this.View(new AddPartTypeRequestData
                                        {
                                            Name = request.Name
                                        });
            }

            return this.RedirectToAction("Create", "Parts");
        }
    }
}

