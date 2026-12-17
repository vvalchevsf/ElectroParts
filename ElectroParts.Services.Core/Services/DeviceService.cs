namespace ElectroParts.Services.Core.Services
{    
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Contracts.Common;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Common.Request;
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;   
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;    
    using System.ComponentModel.DataAnnotations;    
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;
    
    public class DeviceService : IDeviceService
    {

        private readonly IDeviceRepository deviceRepository;
        private readonly IManufacturerRepository manufacturerRepository; 
        private readonly IDeviceTypeRepository deviceTypeRepository;
        private readonly IDevicePartOperations devicePartOperations;
        private readonly ILogger<DeviceService> logger;        

        public DeviceService(IDeviceRepository deviceRepository, 
                             IManufacturerRepository manufacturerRepository,                              
                             IDeviceTypeRepository deviceTypeRepository,
                             IDevicePartOperations devicePartOperations,
                             ILogger<DeviceService> logger)
        {           
            this.deviceRepository = deviceRepository;
            this.manufacturerRepository = manufacturerRepository;
            this.deviceTypeRepository = deviceTypeRepository;
            this.devicePartOperations = devicePartOperations;
            this.logger= logger;
        }//End of constructor

        public async Task<ServiceResponse<GetDevicesPageResponseData>> GetAllByPageAsync(GetDevicesRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse<GetDevicesPageResponseData>(
                    ServiceResponseStatus.ValidationError, null, validationResults);
            }

            int skipEntries = (requestData.Page - 1) * requestData.TakeEntries;
            try
            {
                var query = this.deviceRepository.GetAllAsNoTracking();

                if (!string.IsNullOrWhiteSpace(requestData.SearchTerm))
                {
                    string searchTerm = requestData.SearchTerm.Trim().ToLower();

                    query = query.Where(d =>
                        d.Name.ToLower().Contains(searchTerm) ||
                        (d.Model != null && d.Model.ToLower().Contains(searchTerm)));
                }

                if (requestData.DeviceTypeId > 0)
                {
                    query = query.Where(d => d.DeviceTypeId == requestData.DeviceTypeId);
                }
                int entries = await query.CountAsync();

                var responseData = new GetDevicesPageResponseData
                {
                    TotalEntries = entries
                };


                if (entries == 0)
                {
                    return CreateResponse<GetDevicesPageResponseData>(
                                ServiceResponseStatus.NotEntries,responseData, "Няма намерени записи");
                }

                if (skipEntries >= entries)
                {
                    return CreateResponse<GetDevicesPageResponseData>(ServiceResponseStatus.InvalidInput, responseData,
                        "Невалиден номер на страница.");
                }
                responseData.Devices = await query
                                           .OrderBy(d => d.Name.ToLower())
                                           .ThenBy(d=>d.Model)                  
                                           .Skip(skipEntries)
                                           .Take(requestData.TakeEntries)
                                           .Select(d => new GetDeviceResponseData
                                           {
                                               Id = d.Id,
                                               Name = d.Name,
                                               Model = d.Model,
                                               DeviceTypeName = d.DeviceType.Name,
                                               ManufacturerId = d.ManufacturerId,
                                               ManufacturerName = d.Manufacturer.Name
                                           })
                                           .ToArrayAsync();                

                return CreateResponse<GetDevicesPageResponseData>(ServiceResponseStatus.Success, responseData);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving devices.");
                return CreateResponse<GetDevicesPageResponseData>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на устройства.");
            }//End of catch block            
        }//End of GetAllByPageAsync method

        public async Task<ServiceResponse<GetDeviceDetailsResponseData?>> GetDetailsAsync(int deviceId)
        {           
            if (deviceId <= 0)
            {
                return CreateResponse<GetDeviceDetailsResponseData?>(
                                 ServiceResponseStatus.InvalidInput, null, "Невалиден идентификатор на устройство.");
            }

            try
            {                
                var deviceDetails = await this.deviceRepository
                                               .GetAllAsNoTracking()
                                               .Where(d => d.Id == deviceId)
                                               .Select(d => new GetDeviceDetailsResponseData
                                               {
                                                   Id = d.Id,
                                                   DeviceTypeId = d.DeviceTypeId,
                                                   Name = d.Name,
                                                   Model = d.Model,
                                                   DeviceTypeName = d.DeviceType.Name,
                                                   ManufacturerId = d.ManufacturerId,
                                                   ManufacturerName = d.Manufacturer.Name,
                                                   Description = d.Description,
                                                   CreatedOn = d.CreatedOn,
                                                   Parts = d.DeviceParts
                                               .Select(dp => new PartReferenceResponseData
                                               {
                                                   Id = dp.PartId,
                                                   Name = dp.Part.Name
                                               })
                                                          .ToArray()
                                               })
                                               .FirstOrDefaultAsync();
                if (deviceDetails == null)
                {
                        return CreateResponse<GetDeviceDetailsResponseData?>(
                                     ServiceResponseStatus.NotFound, null, "Устройството не е намерено.");
                }
                
                return CreateResponse<GetDeviceDetailsResponseData?>(ServiceResponseStatus.Success, deviceDetails);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving device.");
                return CreateResponse<GetDeviceDetailsResponseData?>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на устройството.");
            }//End of catch block
        }//End of GetDetailsAsync method

        public async Task<ServiceResponse> AddAsync(AddDeviceRequestData requestData, string userId)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на потребител.");
            }
            try
            {
                if (await deviceRepository.AnyAsync(d => d.Name.ToLower() == requestData.Name.ToLower()
                                                           && d.Model == requestData.Model))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува такова устройство.");
                }

                if (!await deviceTypeRepository.AnyAsync(dt => dt.Id == requestData.DeviceTypeId))
                    {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма тип устроства с този идентификатор.");
                }

                if (!await manufacturerRepository.AnyAsync(m => m.Id == requestData.ManufacturerId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма производител с този идентификатор.");
                }

                var device = new Device
                {
                    Name = requestData.Name,
                    Model = requestData.Model,
                    DeviceTypeId = requestData.DeviceTypeId,
                    ManufacturerId = requestData.ManufacturerId,
                    Description = requestData.Description,
                    CreatedOn = DateTime.UtcNow,
                    CreatedByUserId = userId
                };

                await this.deviceRepository.AddAsync(device);
                await this.deviceRepository.SaveChangesAsync();
                return new ServiceResponse { Status = ServiceResponseStatus.Success };
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a new device.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на ново устройство.");

            }//End of catch block
        }//End of AddAsync method

        public async Task<ServiceResponse> UpdateAsync( UpdateDeviceRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }
                        
            try
            {
                var device=await deviceRepository.GetAll().FirstOrDefaultAsync(d => d.Id == requestData.Id); 

                if (device == null)
                    {
                        return CreateResponse( ServiceResponseStatus.NotFound, "Устройството не е намерено.");
                    }
                if (await deviceRepository.AnyAsync(d => d.Id!=requestData.Id 
                                                         && d.Name.ToLower() == requestData.Name.ToLower()
                                                         && d.Model == requestData.Model))
                    {
                        return CreateResponse(
                            ServiceResponseStatus.DuplicateRecord, "Вече съществува такова устройство.");
                    }

                if(!await deviceTypeRepository.AnyAsync(dt=>dt.Id==requestData.DeviceTypeId))
                    {
                        return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма тип устроства с този идентификатор.");
                    }

                if (!await manufacturerRepository.AnyAsync(m=>m.Id==requestData.ManufacturerId))
                    {
                        return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма производител с този идентификатор.");
                    }
                
                    device.Name = requestData.Name;
                    device.Model = requestData.Model;
                    device.DeviceTypeId = requestData.DeviceTypeId;
                    device.ManufacturerId = requestData.ManufacturerId;
                    device.Description = requestData.Description;
             
                await this.deviceRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);

            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while updating a device.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при актуализирането на устройството.");
            }//End of catch block
        }//End of UpdateAsync method

         
        public async Task<ServiceResponse> RemoveAsync(int removeId)
        {
            if (removeId <= 0)
            {
                return CreateResponse(
                                 ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на устройство.");
            }

            try
            {
                var deviceDelete = await this.deviceRepository.GetAll().FirstOrDefaultAsync(d => d.Id == removeId); 
                if (deviceDelete==null)
                {
                    return CreateResponse(
                                 ServiceResponseStatus.NotFound, "Устройството не е намерено.");
                }

                
                deviceRepository.Remove(deviceDelete);
                await deviceRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing device.");
                return CreateResponse
                    (ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на устройството.");
            }//End of catch block
        }//End of RemoveAsync( method

        //--Common
        public Task<ServiceResponse> AddPartToDeviceAsync(AddPartToDeviceRequestData requestData)
        {
            return this.devicePartOperations.AddPartToDeviceAsync(requestData);
        }

        public Task<ServiceResponse> RemovePartFromDeviceAsync(RemovePartFromDeviceRequestData requestData)
        {
            return this.devicePartOperations.RemovePartFromDeviceAsync(requestData);
        }

        public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await deviceRepository.CountEntriesAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of registered devices..");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default,
                    "Възникна грешка при извличането на броя записани устройства.");
            }//End of catch block

        }//End of GetEntriesCountAsync method
    }
}

