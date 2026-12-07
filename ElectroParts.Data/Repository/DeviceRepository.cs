namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;
    
    public class DeviceRepository : BaseRepository<Device>, IDeviceRepository
    {
        public DeviceRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

    }
}
