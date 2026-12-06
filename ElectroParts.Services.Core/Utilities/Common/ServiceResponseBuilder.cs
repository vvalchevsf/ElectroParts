namespace ElectroParts.Services.Core.Utilities.Common
{
    using ElectroParts.Services.Core.Data.Common;
    using System.ComponentModel.DataAnnotations;

    public static class ServiceResponseBuilder
    {
        public static ServiceResponse CreateResponse(ServiceResponseStatus status, string? errorMessage = default)
        {
            return new ServiceResponse
            {
                Status = status,
                ErrorsMessage = errorMessage
            };
        }

        public static ServiceResponse CreateResponse(ServiceResponseStatus status, ICollection<ValidationResult> validationResults)
        {
            return new ServiceResponse
            {
                Status = status,
                ErrorsMessage = string.Join(" ", validationResults.Select(v => v.ErrorMessage).Where(em => !string.IsNullOrWhiteSpace(em)))
            };
        }

        public static ServiceResponse<T> CreateResponse<T>(ServiceResponseStatus status, T? data=default, string? errorMessage = default)
        {
            return new ServiceResponse<T>
            {
                Status = status,
                ErrorsMessage = errorMessage,
                Data = data
            };            
        }

        public static ServiceResponse<T> CreateResponse<T>(ServiceResponseStatus status, T? data, ICollection<ValidationResult> validationResults)
        {
            return new ServiceResponse<T>
            {
                Status = status,
                ErrorsMessage = string.Join(" ", validationResults.Select(v => v.ErrorMessage).Where(em => !string.IsNullOrWhiteSpace(em))),
                Data = data
            };
        }
    }
}
