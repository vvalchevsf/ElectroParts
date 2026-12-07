namespace ElectroParts.Services.Core.Services
{
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.DeviceType.Request;
    using ElectroParts.Services.Core.Data.DeviceType.Response;
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Common.ServiceConstants.DeviceType;
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;
   
    public class DeviceTypeService : IDeviceTypeService
    {
        private readonly IDeviceTypeRepository deviceTypeRepository;
        private readonly IDeviceRepository deviceRepository;
        private readonly ILogger<DeviceTypeService> logger;

        public DeviceTypeService(IDeviceTypeRepository deviceTypeRepository, IDeviceRepository deviceRepository, ILogger<DeviceTypeService> logger)
        {
            this.deviceTypeRepository = deviceTypeRepository;
            this.deviceRepository = deviceRepository;
            this.logger = logger;
        }//End of constructor

        public async Task<ServiceResponse<IEnumerable<GetDeviceTypesResponseData>>> GetAllAsync()
        {
            try
            {
                IEnumerable<GetDeviceTypesResponseData> deviceTypes = await this.deviceTypeRepository.GetAllAsNoTracking()
                    .OrderBy(dt => dt.Id)
                    .Select(dt => new GetDeviceTypesResponseData
                    {
                        Id = dt.Id,
                        Name = dt.Name
                    })
                    .ToArrayAsync();
                return CreateResponse<IEnumerable<GetDeviceTypesResponseData>>
                    (ServiceResponseStatus.Success, deviceTypes);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving device types.");
                return CreateResponse<IEnumerable<GetDeviceTypesResponseData>>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на типовете устройства.");

            }//End of catch block
        }//End of GetAllAsync method

        public async Task<ServiceResponse> AddAsync(AddDeviceTypeRequestData request)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(request, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            try
            {
                if (await this.deviceTypeRepository.CountEntriesAsync() >= MaxAvailableDeviceTypes)
                {
                    return CreateResponse(
                        ServiceResponseStatus.InvalidOperation, $"Не могат да се добавят повече от {MaxAvailableDeviceTypes} типа устройства.");
                }

                var name = request.Name.Trim();
                if (await this.deviceTypeRepository.AnyAsync(dp=>dp.Name.ToLower()==name.ToLower()))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува тип устройство със същото име.");
                }

                var deviceType = new DeviceType
                {
                    Name = name
                };

                await this.deviceTypeRepository.AddAsync(deviceType);
                await this.deviceTypeRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a new device type.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на нов тип устройство.");
            }//End of catch block
        }//End of AddAsync method

        public async Task<ServiceResponse> UpdateAsync(UpdateDeviceTypeRequestData request)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(request, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            if (request.Id <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на тип устройство.");
            }

            try
            {
                var name = request.Name.Trim();
                DeviceType? deviceType = await this.deviceTypeRepository.GetAll().FirstOrDefaultAsync(d => d.Id == request.Id);
                
                if (deviceType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Типът устройство не е намерен.");
                }

                if (name.Equals(deviceType.Name))//No changes needed, return success
                {
                    return CreateResponse(ServiceResponseStatus.Success);
                } 
                
                if (!name.Equals(deviceType.Name, StringComparison.OrdinalIgnoreCase) 
                    && await this.deviceTypeRepository.AnyAsync(dp => dp.Name.ToLower() == name.ToLower()))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува тип устройство със същото име.");
                }  
                
                deviceType.Name = name;
                this.deviceTypeRepository.Update(deviceType);
                await this.deviceTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while updating a device type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при актуализирането на типa устройство.");
            }//End of catch block
        }//End of UpdateAsync method

        public async Task<ServiceResponse> RemoveAsync(int deviceTypeId)
        {
            if (deviceTypeId <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на тип устройство.");
            }

            try
            {
                DeviceType? deviceType = await this.deviceTypeRepository.GetAll().FirstOrDefaultAsync(d => d.Id ==deviceTypeId); ;
                if (deviceType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Типът устройство не е намерен.");
                }

                if (await this.deviceRepository.AnyAsync(d=>d.DeviceTypeId==deviceTypeId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.Conflict, "Типът устройство не може да бъде изтрит, тъй като е свързан със съществуващи устройства.");
                }

                this.deviceTypeRepository.Remove(deviceType);
                await this.deviceTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing a device type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на типа устройства.");
            }//End of catch block
        }//End of RemoveAsync method

        public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await deviceTypeRepository.CountEntriesAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of registered device types.");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default,
                    "Възникна грешка при извличането на броя типове устройства устройства.");
            }//End of catch block

        }//End of GetEntriesCountAsync method
    }
}
