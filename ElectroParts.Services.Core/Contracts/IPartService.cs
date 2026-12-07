namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Contracts.Common;
    using ElectroParts.Services.Core.Data.Common;   
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Part.Response;

    public interface IPartService:IBaseService, IDevicePartOperations
    {
        Task<ServiceResponse<IEnumerable<GetPartsResponseData>>> GetAllByPageAsync(GetPartsRequestData requestData);
        Task<ServiceResponse<GetPartDetailsResponseData?>> GetDetailsAsync(int partId);
        Task<ServiceResponse> AddAsync(AddPartRequestData requestData, string userId);
        Task<ServiceResponse> UpdateAsync(UpdatePartRequestData requestData);
        Task<ServiceResponse> RemoveAsync(int removeId);
        //----
        Task<ServiceResponse<GetPartCreateDataResponseData>> GetPartCreateDataAsync();
    }
}
