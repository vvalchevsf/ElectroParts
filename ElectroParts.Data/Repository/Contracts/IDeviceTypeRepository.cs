namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IDeviceTypeRepository : IRepository<DeviceType>
    {
        Task<bool> AnyDeviceTypeByNameAsync(string name);
        
    }    
}
