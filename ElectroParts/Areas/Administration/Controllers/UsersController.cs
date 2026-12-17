namespace ElectroParts.Areas.Administration.Controllers
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.User.Request;
    using ElectroParts.Web.ViewModels.User;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;
    using static ElectroParts.Common.ApplicationConstants;

    [Area("Administration")]
    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        private readonly IUsersService usersService;

        public UsersController(IUsersService usersService)
        {
            this.usersService = usersService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = DefaultPageNumber)
        {
            GetUsersRequestData requestData = new()
            {
                Page = page,
                TakeEntries=DefaultTakeEntries
            };
            
            var countResponse = await this.usersService.GetEntriesCountAsync();

            if (countResponse.Status != ServiceResponseStatus.Success)
            {
                ModelState.AddModelError(string.Empty, countResponse.ErrorsMessage!);
                return View(new UsersListViewModel());
            }

            int totalEntries = countResponse.Data;
            int totalPages = (int)Math.Ceiling(
                (double)totalEntries / requestData.TakeEntries);

            var usersResponse = await this.usersService.GetAllByPageAsync(requestData);

            if (usersResponse.Status != ServiceResponseStatus.Success)
            {
                ModelState.AddModelError(string.Empty, usersResponse.ErrorsMessage!);
                return View(new UsersListViewModel());
            }

            UsersListViewModel viewModel = new()
            {
                Users = usersResponse.Data!.Select(u => new UserListViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    Roles = u.Roles
                }),
                CurrentPage = page,
                TotalPages = totalPages,
                TakeEntries = requestData.TakeEntries,
                TotalEntries = totalEntries,
                CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
            };
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string userId)
        {            
            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var response = await this.usersService.ChangeRoleAsync(userId, currentUserId);

            if (response.Status != ServiceResponseStatus.Success)
            {
                TempData["ErrorMessage"] = response.ErrorsMessage;
            }
            else
            {
                TempData["SuccessMessage"] = "Ролята на потребителя е променена успешно.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
