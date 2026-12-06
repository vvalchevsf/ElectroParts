namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IDeviceRepository : IRepository<Device>
    {
        Task<bool> AnyDeviceTypeAddedByIdAsync(int typeId);
        Task<bool> AnyManufacturerAddedByIdAsync(int manufacturerId);
        Task<bool> AnyDeviceByIdAsync(int deviceId);
    }
}
