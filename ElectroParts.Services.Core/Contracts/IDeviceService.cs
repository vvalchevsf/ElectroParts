namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;

    public interface IDeviceService
    {
        Task<IEnumerable<GetDevicesResponseData>> GetAllAsync(
              GetDevicesRequestData requestData);
        Task<GetDeviceDetailsResponseData?> GetDetailsAsync(
             GetDeviceDetailsRequestData requestData);

        Task AddAsync(AddDeviceRequestData requestData, string? userId);

        Task<bool> UpdateAsync(int id, UpdateDeviceRequestData requestData);

        Task<bool> DeleteAsync(int id);

        Task<bool> AddPartAsync(int deviceId, int partId);

        Task<bool> RemovePartAsync(int deviceId, int partId);
    }
}
