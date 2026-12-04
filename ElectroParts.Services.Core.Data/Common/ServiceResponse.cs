namespace ElectroParts.Services.Core.Data.Common
{
    public class ServiceResponse
    {
        public ServiceResponseStatus Status { get; set; }
        public IEnumerable<string> ErrorsMessages { get; set; } = new List<string>();
    }

    public class ServiceResponse<T> : ServiceResponse
    {       
        public T Data { get; set; } = default!;        
    }
}

