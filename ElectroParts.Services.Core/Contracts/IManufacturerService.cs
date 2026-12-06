namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Services.Core.Data.Manufacturer.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IManufacturerService: IBaseService
    {
        
        Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllAsync();//Removeed???
        Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllByPageAsync(GetManufacturersRequestData requestData);
        Task<ServiceResponse> AddAsync(AddManufacturerRequestData requestData);
        Task<ServiceResponse> RemoveAsync(int id);

        //Task GetCountAsync();


    }
}
