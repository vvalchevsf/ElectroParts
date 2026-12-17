namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Contracts.Common;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.User.Request;
    using ElectroParts.Services.Core.Data.User.Response;

    public interface IUsersService : IBaseService
    {
        Task<ServiceResponse<IEnumerable<GetUsersResponseData>>> GetAllByPageAsync(GetUsersRequestData requestData);

        Task<ServiceResponse> ChangeRoleAsync(string userId, string currentUserId);

        Task<ServiceResponse<GetUsersRoleCountsResponseData>> GetUsersRoleCountsAsync();

    }
}
