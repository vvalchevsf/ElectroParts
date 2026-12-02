namespace ElectroParts.Services.Contracts
{
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Part.Response;

    public interface IPartService
    {
        Task<IEnumerable<GetPartsResponseData>> GetAllAsync(
            GetPartsRequestData requestData);

        Task<GetPartDetailsResponseData?> GetDetailsAsync(
            GetPartDetailsRequestData requestData);

        Task AddAsync(AddPartRequestData requestData, string? userId);
    }
}
