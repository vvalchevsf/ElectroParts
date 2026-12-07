namespace ElectroParts.Services.Core.Contracts.Common
{   
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Common.Request;
    using ElectroParts.Services.Core.Data.Device.Request;
    public interface IDevicePartOperations
    {
        Task<ServiceResponse> AddPartToDeviceAsync(AddPartToDeviceRequestData requestData);

        Task<ServiceResponse> RemovePartFromDeviceAsync(RemovePartFromDeviceRequestData requestData);
    }
}
