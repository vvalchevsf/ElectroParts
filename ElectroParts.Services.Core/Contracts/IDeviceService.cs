namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IDeviceService: IBaseService
    {
        Task<ServiceResponse<IEnumerable<GetDevicesResponseData>>> GetAllByPageAsync(GetDevicesRequestData requestData);
        Task<ServiceResponse<GetDeviceDetailsResponseData?>> GetDetailsAsync( int deviceId);

        Task <ServiceResponse> AddAsync(AddDeviceRequestData requestData, string userId);

        Task<ServiceResponse> UpdateAsync(UpdateDeviceRequestData requestData);

        Task<ServiceResponse> RemoveAsync(int id);

        Task<ServiceResponse> AddPartAsync(int deviceId, int partId);

        Task<ServiceResponse> RemovePartAsync(int deviceId, int partId);
    }
}
