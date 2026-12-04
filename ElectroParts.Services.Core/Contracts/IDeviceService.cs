namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IDeviceService
    {
        Task<ServiceResponse<IEnumerable<GetDevicesResponseData>>> GetAllAsync(
              GetDevicesRequestData requestData);
        Task<ServiceResponse<GetDeviceDetailsResponseData?>> GetDetailsAsync(
             GetDeviceDetailsRequestData requestData);

        Task <ServiceResponse> AddAsync(AddDeviceRequestData requestData, string? userId);

        Task<ServiceResponse> UpdateAsync(int id, UpdateDeviceRequestData requestData);

        Task<ServiceResponse> DeleteAsync(int id);

        Task<ServiceResponse> AddPartAsync(int deviceId, int partId);

        Task<ServiceResponse> RemovePartAsync(int deviceId, int partId);
    }
}
