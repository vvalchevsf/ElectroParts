namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IPartRepository : IRepository<Part>
    {
        Task<bool> AnyPartTypeAddedByIdAsync(int typeId);
        Task<bool> AnyManufacturerAddedByIdAsync(int manufacturerId);
    }
}
