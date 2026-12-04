namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Services.Core.Data.Manufacturer.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IManufacturerService
    {
        Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllAsync(
            GetManufacturersRequestData requestData);

        Task<ServiceResponse> AddAsync(AddManufacturerRequestData requestData);

        //Task GetCountAsync();


    }
}
