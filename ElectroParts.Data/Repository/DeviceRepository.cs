namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;
    using Microsoft.EntityFrameworkCore;

    public class DeviceRepository : BaseRepository<Device>, IDeviceRepository
    {
        public DeviceRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<bool> AnyTypeAsync(int typeId)
        {
            return await this.DbSet.AnyAsync(dt => dt.DeviceType.Id == typeId);
        }
    }
}
