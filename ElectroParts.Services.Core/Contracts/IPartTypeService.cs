namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.PartType.Request;
    using ElectroParts.Services.Core.Data.PartType.Response;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Contracts.Common;

    public interface IPartTypeService:IBaseService
    {
        Task<ServiceResponse<IEnumerable<GetPartTypesResponseData>>> GetAllAsync();
        Task<ServiceResponse> AddAsync(AddPartTypeRequestData request);
        Task<ServiceResponse> RemoveAsync(int partTyleId);
    }
}

