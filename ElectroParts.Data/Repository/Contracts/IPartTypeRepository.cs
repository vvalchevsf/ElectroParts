namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IPartTypeRepository : IRepository<PartType>
    {
        Task<bool> AnyAsync(string name);
        Task<PartType?> GetByIdAsync(int id);
    }
}
