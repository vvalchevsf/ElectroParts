namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;    
    public class ManufacturerRepository : BaseRepository<Manufacturer>, IManufacturerRepository
    {
        public ManufacturerRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }
        
    }
}
