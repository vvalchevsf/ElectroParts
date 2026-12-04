namespace ElectroParts.Services.Core.Data.Common.Models
{
    public abstract class ServiceResponseStatusModel
    {
        public ServiceResponseStatus Status { get; set; }
        public IEnumerable<string> ErrorsMessages { get; set; } = new List<string>();
    }
}
