namespace ElectroParts.Services.Core.Services
{
  
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;    
    using ElectroParts.Services.Core.Data.User.Request;
    using ElectroParts.Services.Core.Data.User.Response;
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;

    public class UsersService : IUsersService
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<UsersService> logger;

        public UsersService(UserManager<IdentityUser> userManager,
                            RoleManager<IdentityRole> roleManager,
                            ILogger<UsersService> logger)
        {
            this.userManager = userManager;
            this.roleManager=roleManager;
            this.logger = logger;
        }

        public async Task<ServiceResponse<IEnumerable<GetUsersResponseData>>> GetAllByPageAsync(GetUsersRequestData requestData)
        {


            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse<IEnumerable<GetUsersResponseData>>(
                    ServiceResponseStatus.ValidationError, null, validationResults);
            }

            int skipEntries = (requestData.Page - 1) * requestData.TakeEntries;

            try
            {

                int totalEntries = await this.userManager.Users.CountAsync();

                if (skipEntries >= totalEntries)
                {
                    return CreateResponse<IEnumerable<GetUsersResponseData>>(
                        ServiceResponseStatus.InvalidInput, null, "Невалиден номер на страница.");
                }

                var registeredUsers = await this.userManager.Users
                    .AsNoTracking()
                    .OrderBy(u => u.UserName)
                    .ThenBy(u => u.Id)
                    .Skip(skipEntries)
                    .Take(requestData.TakeEntries)
                    .ToListAsync();                            

                List<GetUsersResponseData> users = new();
                

                foreach (IdentityUser user in registeredUsers)
                {
                    IList<string> roles = await this.userManager.GetRolesAsync(user);

                    users.Add(new GetUsersResponseData
                    {
                        Id = user.Id,
                        UserName = user.UserName!,
                        Email = user.Email!,
                        Roles = roles
                    });
                }

                return CreateResponse(ServiceResponseStatus.Success, users.AsEnumerable());                
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the users.");
                return CreateResponse<IEnumerable<GetUsersResponseData>>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на потребителите.");
            }//End of catch block            
        }//End of GetAllByPageAsync method

        public async Task<ServiceResponse> ChangeRoleAsync(string userId, string currentUserId)
        {
            if (userId == currentUserId)
            {
                return CreateResponse(ServiceResponseStatus.InvalidOperation,
                    "Не можете да променяте собствената си роля.");
            }
            try
            {
                IdentityUser? user = await this.userManager.FindByIdAsync(userId);

                if (user == null)
                {
                    return CreateResponse(ServiceResponseStatus.NotFound,
                        "Потребителят не е намерен.");
                }

                IList<string> roles = await this.userManager.GetRolesAsync(user);

                if (roles.Contains("Administrator"))
                {
                    IList<IdentityUser> administrators =await this.userManager.GetUsersInRoleAsync("Administrator");

                    if (administrators.Count <= 1)
                    {
                        return CreateResponse(ServiceResponseStatus.InvalidOperation,
                            "Не можете да премахнете последния администратор.");
                    }

                    IdentityResult addUserResult = await this.userManager
                                                             .AddToRoleAsync(user, "User");

                    if (!addUserResult.Succeeded)
                    {
                        return CreateResponse(ServiceResponseStatus.GeneralError,
                            "Възникна грешка при добавянето на потребителската роля.");
                    }

                    IdentityResult removeAdminResult = await this.userManager
                        .RemoveFromRoleAsync(user, "Administrator");

                    if (!removeAdminResult.Succeeded)
                    {
                        // Roll back the User role if the operation fails.
                        await this.userManager.RemoveFromRoleAsync(user, "User");

                        return CreateResponse(ServiceResponseStatus.GeneralError,
                            "Възникна грешка при премахването на администраторската роля.");
                    }

                    return CreateResponse(ServiceResponseStatus.Success);
                }

                IdentityResult addResult = await this.userManager
                                .AddToRoleAsync(user, "Administrator");

                if (!addResult.Succeeded)
                {
                    return CreateResponse(ServiceResponseStatus.GeneralError,
                        "Възникна грешка при добавянето на администраторската роля.");
                }

                IdentityResult removeUserResult = await this.userManager
                    .RemoveFromRoleAsync(user, "User");

                if (!removeUserResult.Succeeded)
                {
                    // Roll back the Administrator role if the operation fails.
                    await this.userManager.RemoveFromRoleAsync(user, "Administrator");

                    return CreateResponse(ServiceResponseStatus.GeneralError,
                        "Възникна грешка при премахването на потребителската роля.");
                }

                return CreateResponse(ServiceResponseStatus.Success);
                                
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while changing a user's role.");

                return CreateResponse(ServiceResponseStatus.GeneralError,
                    "Възникна грешка при промяната на ролята.");
            }//End of catch block
        }//End of ChangeRoleAsync method


        public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await this.userManager.Users.CountAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of users.");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default, "Възникна грешка при извличането на броя потребители.");
            }//End of catch block
        }//End of GetEntriesCountAsync method

        public async Task<ServiceResponse<GetUsersRoleCountsResponseData>> GetUsersRoleCountsAsync()
        {
            try
            {
                int totalUsers = await this.userManager.Users.CountAsync();

                IList<IdentityUser> administrators =
                    await this.userManager.GetUsersInRoleAsync("Administrator");

                int totalAdministrators = administrators.Count;

                GetUsersRoleCountsResponseData userCountsByRole = new()
                {
                    Administrators = totalAdministrators,
                    RegularUsers = totalUsers - totalAdministrators
                };

                return CreateResponse(
                    ServiceResponseStatus.Success,
                    userCountsByRole);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving user counts by role.");

                return CreateResponse<GetUsersRoleCountsResponseData>(
                    ServiceResponseStatus.GeneralError,
                    null,
                    "Възникна грешка при извличането на броя потребители по роли.");
            }//End of catch block
        }//End of GetUsersRoleCountsAsync method


    }
}
