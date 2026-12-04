namespace ElectroParts.Services.Core.Data.Common
{
    using ElectroParts.Services.Core.Data.Common.Models;
    public class ServiceResponse : ServiceResponseStatusModel
    {
       
    }

    public class ServiceResponse<T> : ServiceResponseStatusModel
    {       
        public T? Data { get; set; } = default!;        
    }
}

