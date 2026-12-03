namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.DeviceType.Request;
    using ElectroParts.Services.Core.Data.DeviceType.Response;

    public interface IDeviceTypeService
    {
        Task<IEnumerable<GetDeviceTypesResponseData>> GetAllAsync();

        Task<bool> AddAsync(AddDeviceTypeRequestData request);
    }
}

