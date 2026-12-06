namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;
    using Microsoft.EntityFrameworkCore;

    public class PartRepository : BaseRepository<Part>, IPartRepository
    {
        public PartRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<bool> AnyPartTypeAddedByIdAsync(int typeId)
        {
            return await this.DbSet.AnyAsync(dt => dt.PartType.Id == typeId);
        }

        public async Task<bool> AnyManufacturerAddedByIdAsync(int manufacturerId)
        {
            return await this.DbSet.AnyAsync(d => d.Manufacturer.Id == manufacturerId);
        }       

    }
}
