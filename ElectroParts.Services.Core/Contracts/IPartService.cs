namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Part.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IPartService
    {
        Task<ServiceResponse<IEnumerable<GetPartsResponseData>>> GetAllAsync(
            GetPartsRequestData requestData);

        Task<ServiceResponse<GetPartDetailsResponseData?>> GetDetailsAsync(
            GetPartDetailsRequestData requestData);

        Task<ServiceResponse> AddAsync(AddPartRequestData requestData);

        Task<ServiceResponse<GetPartCreateDataResponseData>> GetPartCreateDataAsync();
    }
}
