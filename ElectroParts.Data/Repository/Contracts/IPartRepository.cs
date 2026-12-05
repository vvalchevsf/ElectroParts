namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IPartRepository : IRepository<Part>
    {
        Task<bool> AnyTypeAsync(int typeId);
    }
}
