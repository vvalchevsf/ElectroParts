namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;
    using Microsoft.EntityFrameworkCore;

    public class PartTypeRepository : BaseRepository<PartType>, IPartTypeRepository
    {
        public PartTypeRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }
        public async Task<bool> AnyAsync(string name)
        {
            return await this.DbSet.AnyAsync(dt => dt.Name.ToLower() == name.ToLower());
        }

        public async Task<PartType?> GetByIdAsync(int id)
        {
            return await this.DbSet.FindAsync(id);
        }
        
    }
}
