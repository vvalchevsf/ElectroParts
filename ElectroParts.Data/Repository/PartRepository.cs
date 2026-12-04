namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    public class PartRepository : BaseRepository<Part>, IPartRepository
    {
        public PartRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }
    
    }
}
