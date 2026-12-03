namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Services.Core.Data.Manufacturer.Response;

    public interface IManufacturerService
    {
        Task<IEnumerable<GetManufacturersResponseData>> GetAllAsync(
            GetManufacturersRequestData requestData);

        Task AddAsync(AddManufacturerRequestData requestData);
    }
}
