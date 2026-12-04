namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.DeviceType.Request;
    using ElectroParts.Services.Core.Data.DeviceType.Response;
    using ElectroParts.Services.Core.Data.Common;

    public interface IDeviceTypeService
    {
        Task<ServiceResponse<IEnumerable<GetDeviceTypesResponseData>>> GetAllAsync();

        Task<ServiceResponse> AddAsync(AddDeviceTypeRequestData request);
    }
}

