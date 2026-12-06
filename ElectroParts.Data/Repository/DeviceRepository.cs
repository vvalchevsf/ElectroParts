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

        public async Task<bool> AnyDeviceTypeAddedByIdAsync(int typeId)
        {
            return await this.DbSet.AnyAsync(dt => dt.DeviceType.Id == typeId);
        }

        public async Task<bool> AnyManufacturerAddedByIdAsync(int manufacturerId)
        {
            return await this.DbSet.AnyAsync(d => d.Manufacturer.Id == manufacturerId);
        }

        public async Task<bool> AnyDeviceByIdAsync(int deviceId)
        {
            return await this.DbSet.AnyAsync(d => d.Id == deviceId);
        }
                


    }
}
