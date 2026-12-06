namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.Common;
    public interface IBaseService
    {
        Task<ServiceResponse<int>> GetEntriesCountAsync();
    }
}
