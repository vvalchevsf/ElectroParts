namespace ElectroParts.Services.Core.Contracts
{
    using ElectroParts.Services.Core.Data.PartType.Request;
    using ElectroParts.Services.Core.Data.PartType.Response;

    public interface IPartTypeService
    {
        Task<IEnumerable<GetPartTypesResponseData>> GetAllAsync();

        Task<bool> AddAsync(AddPartTypeRequestData request);
    }
}

