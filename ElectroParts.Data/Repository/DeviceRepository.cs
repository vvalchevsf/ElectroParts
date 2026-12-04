namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    public class DeviceRepository : BaseRepository<Device>, IDeviceRepository
    {
        public DeviceRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}
