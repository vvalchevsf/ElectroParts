namespace ElectroParts.Data.Repository.Contracts
{
    using ElectroParts.Data.Repository.Contracts.Common;
    using ElectroParts.Data.Models;
    public interface IManufacturerRepository : IRepository<Manufacturer>
    {
        Task<bool> AnyManufacturerByIdAsync(int manufacturerId);
        Task<bool> AnyManufacturerByNameAsync(string name);
    }
}
