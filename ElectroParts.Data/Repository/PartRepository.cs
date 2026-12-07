namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;
    public class PartRepository : BaseRepository<Part>, IPartRepository
    {
        public PartRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }

    }
}
