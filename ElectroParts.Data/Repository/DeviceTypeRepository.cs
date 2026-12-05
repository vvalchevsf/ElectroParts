namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using Microsoft.EntityFrameworkCore;
    public class DeviceTypeRepository : BaseRepository<DeviceType>, IDeviceTypeRepository
    {
        public DeviceTypeRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<bool> AnyAsync(string name)
        {
            return await this.DbSet.AnyAsync(dt => dt.Name.ToLower() == name.ToLower());
        }

        public async Task<DeviceType?> GetByIdAsync(int id)
        {
            return await this.DbSet.FindAsync(id);
        }

    }
}
