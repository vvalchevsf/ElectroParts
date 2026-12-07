namespace ElectroParts.Data.Repository
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Common;
    using ElectroParts.Data.Repository.Contracts;

    public class PartTypeRepository : BaseRepository<PartType>, IPartTypeRepository
    {
        public PartTypeRepository(ElectroPartsDbContext dbContext)
            : base(dbContext)
        {
        }        
    }
}
