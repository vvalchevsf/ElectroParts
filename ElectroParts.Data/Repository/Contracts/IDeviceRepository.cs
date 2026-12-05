namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IDeviceRepository : IRepository<Device>
    {
        Task<bool> AnyTypeAsync(int typeId);
    }
}
