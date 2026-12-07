namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Contracts.Common;

    public interface IDeviceService: IBaseService, IDevicePartOperations
    {
        Task<ServiceResponse<IEnumerable<GetDevicesResponseData>>> GetAllByPageAsync(GetDevicesRequestData requestData);
        Task<ServiceResponse<GetDeviceDetailsResponseData?>> GetDetailsAsync( int deviceId);

        Task <ServiceResponse> AddAsync(AddDeviceRequestData requestData, string userId);

        Task<ServiceResponse> UpdateAsync(UpdateDeviceRequestData requestData);

        Task<ServiceResponse> RemoveAsync(int id);
       
    }
}
