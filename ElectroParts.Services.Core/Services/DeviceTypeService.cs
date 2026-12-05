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
                logger.LogError(ex, "An error occurred while retrieving device types.");
                return CreateResponse<IEnumerable<GetDeviceTypesResponseData>>
                    (ServiceResponseStatus.GeneralError, null, "An error occurred while retrieving device types.");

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
                if (await this.deviceTypeRepository.CountAsync() >= MaxAvailableDeviceTypes)
                {
                    return CreateResponse(
                        ServiceResponseStatus.InvalidOperation, $"Cannot add more than {MaxAvailableDeviceTypes} device types.");
                }

                var name = request.Name.Trim();
                if (await this.deviceTypeRepository.AnyAsync(name))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "A device type with the same name already exists.");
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
                logger.LogError(ex, "An error occurred while adding a new device type.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "An error occurred while adding a new device type.");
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
                    ServiceResponseStatus.InvalidInput, "Invalid device type ID.");
            }

            try
            {
                var name = request.Name.Trim();
                DeviceType? deviceType = await this.deviceTypeRepository.GetByIdAsync(request.Id);
                
                if (deviceType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Device type not found.");
                }

                if (name.Equals(deviceType.Name))//No changes needed, return success
                {
                    return CreateResponse(ServiceResponseStatus.Success);
                } 
                
                if (!name.Equals(deviceType.Name, StringComparison.OrdinalIgnoreCase) 
                    && await this.deviceTypeRepository.AnyAsync(name))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "A device type with the same name already exists.");
                }  
                
                deviceType.Name = name;
                this.deviceTypeRepository.Update(deviceType);
                await this.deviceTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while updating a device type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "An error occurred while updating a device type.");
            }//End of catch block
        }//End of UpdateAsync method

        public async Task<ServiceResponse> RemoveAsync(int id)
        {
            if (id <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Invalid device type ID.");
            }

            try
            {
                DeviceType? deviceType = await this.deviceTypeRepository.GetByIdAsync(id);
                if (deviceType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Device type not found.");
                }

                if (await this.deviceRepository.AnyTypeAsync(id))
                {
                    return CreateResponse(
                        ServiceResponseStatus.Conflict, "Cannot delete device type because it is associated with existing devices.");
                }

                this.deviceTypeRepository.Remove(deviceType);
                await this.deviceTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while removing a device type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "An error occurred while removing a device type.");
            }//End of catch block
        }//End of RemoveAsync method
    }
}
