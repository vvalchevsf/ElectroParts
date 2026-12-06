namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using Microsoft.EntityFrameworkCore;
    public class ManufacturerRepository : BaseRepository<Manufacturer>, IManufacturerRepository
    {
        public ManufacturerRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<bool> AnyManufacturerByIdAsync(int Id)
        {
            return await this.DbSet.AnyAsync(m => m.Id == Id);
        }

        public async Task<bool> AnyManufacturerByNameAsync(string name)
        {
            return await this.DbSet.AnyAsync(mn =>mn.Name.ToLower()==name.ToLower());
        }


    }
}
