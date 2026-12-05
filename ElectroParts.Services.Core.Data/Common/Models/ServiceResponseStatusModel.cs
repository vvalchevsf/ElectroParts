namespace ElectroParts.Services.Core.Data.Common.Models
{
    public abstract class ServiceResponseStatusModel
    {
        public ServiceResponseStatus Status { get; set; } = default;
        public string? ErrorsMessage { get; set; } = default;
    }
}
