namespace ElectroParts.Services.Core.Services
{    
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;   
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Microsoft.IdentityModel.Tokens;
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Common.Constants.EntityValidation;
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;
    


    public class DeviceService : IDeviceService
    {

        private readonly IDeviceRepository deviceRepository;
        private readonly IManufacturerRepository manufacturerRepository;        
        private readonly IPartRepository partRepository;
        private readonly IDeviceTypeRepository deviceTypeRepository;
        private readonly ILogger<DeviceService> logger;        

        public DeviceService(IDeviceRepository deviceRepository, 
                             IManufacturerRepository manufacturerRepository, 
                             IPartRepository partRepository, 
                             IDeviceTypeRepository deviceTypeRepository,
                             ILogger<DeviceService> logger)
        {           
            this.deviceRepository = deviceRepository;
            this.manufacturerRepository = manufacturerRepository;
            this.partRepository = partRepository;
            this.deviceTypeRepository = deviceTypeRepository;
            this.logger= logger;
        }//End of constructor

        public async Task<ServiceResponse<IEnumerable<GetDevicesResponseData>>> GetAllByPageAsync(GetDevicesRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse<IEnumerable<GetDevicesResponseData>>(
                    ServiceResponseStatus.ValidationError, null, validationResults);
            }

            int skipEntries = (requestData.Page - 1) * requestData.TakeEntries;
            try
            {
                int entries = await this.deviceRepository.CountAsync();
                if (entries == 0)
                {
                    return CreateResponse<IEnumerable<GetDevicesResponseData>>(
                                ServiceResponseStatus.NotEntries, Array.Empty<GetDevicesResponseData>(), "Няма намерени записи");
                }

                if (skipEntries >= entries)
                {
                    return CreateResponse<IEnumerable<GetDevicesResponseData>>(ServiceResponseStatus.InvalidInput, null,
                        "Невалиден номер на страница.");
                }

                var data = await this.deviceRepository
                   .GetAllAsNoTracking()
                   .OrderBy(d => d.Id)
                   .Skip(skipEntries)
                   .Take(requestData.TakeEntries)
                   .Select(d => new GetDevicesResponseData
                   {
                       Id = d.Id,
                       Name = d.Name,
                       Model = d.Model,
                       DeviceTypeName = d.DeviceType.Name,
                       ManufacturerId = d.ManufacturerId,
                       ManufacturerName = d.Manufacturer.Name
                   })
                   .ToArrayAsync();

                return new ServiceResponse<IEnumerable<GetDevicesResponseData>> { Status = ServiceResponseStatus.Success, Data = data };
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving devices.");
                return CreateResponse<IEnumerable<GetDevicesResponseData>>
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
                if (!await this.deviceRepository.AnyAsync(d=>d.Id == deviceId))
                {
                    return CreateResponse<GetDeviceDetailsResponseData?>(
                                 ServiceResponseStatus.NotFound, null, "Устройството не е намерено.");
                }

                var deviceDetails =await this.deviceRepository.GetByIdAsync(deviceId);
                var deviceResponse = new GetDeviceDetailsResponseData
                            {
                                Id = deviceDetails!.Id,
                                DeviceTypeId = deviceDetails.DeviceTypeId,
                                Name = deviceDetails.Name,
                                Model = deviceDetails.Model,
                                DeviceTypeName = deviceDetails.DeviceType.Name,
                                ManufacturerId = deviceDetails.ManufacturerId,
                                ManufacturerName = deviceDetails.Manufacturer.Name,
                                Description = deviceDetails.Description,
                                CreatedOn = deviceDetails.CreatedOn,
                                        Parts = deviceDetails.DeviceParts
                                               .Select(dp => new PartReferenceResponseData
                                               {
                                                   Id = dp.PartId,
                                                   Name = dp.Part.Name
                                               })
                                                          .ToArray()
                            };

                return CreateResponse<GetDeviceDetailsResponseData?>(ServiceResponseStatus.Success, deviceResponse);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving device.");
                return CreateResponse<GetDeviceDetailsResponseData?>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на устройстваото.");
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

            if (userId.IsNullOrEmpty())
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

                var device = new ElectroParts.Data.Models.Device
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
                if (!await this.deviceRepository.AnyAsync(d => d.Id == requestData.Id))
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

                var data=await deviceRepository.GetByIdAsync(requestData.Id);
                if (data == null) throw new Exception("Returns a null result despite the existence of a record");
                
                    data.Name = requestData.Name;
                    data.Model = requestData.Model;
                    data.DeviceTypeId = requestData.DeviceTypeId;
                    data.ManufacturerId = requestData.ManufacturerId;
                    data.Description = requestData.Description;
                

                this.deviceRepository.Update(data);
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
                if (!await this.deviceRepository.AnyAsync(d => d.Id == removeId))
                {
                    return CreateResponse(
                                 ServiceResponseStatus.NotFound, "Устройството не е намерено.");
                }

                var deviceDelete = await this.deviceRepository.GetByIdAsync(removeId);
                deviceRepository.Remove(deviceDelete);
                await deviceRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving device.");
                return CreateResponse
                    (ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на устройстваото.");
            }//End of catch block
        }//End of GetDetailsAsync method

        public async Task<ServiceResponse> AddPartAsync(int deviceId, int partId)
        {
            if (deviceId <= 0)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            if (partId <= 0)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            var deviceExists = await this.deviceRepository
                .AnyAsync(d => d.Id == deviceId);

            var partExists = await this.partRepository
                .AnyAsync(p => p.Id == partId);

            if (!deviceExists || !partExists)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.NotFound };
            }

            var device= await this.deviceRepository.GetByIdAsync(deviceId);

            var linkExists = device.DeviceParts.Any(dp => dp.Part.Id == partId);              
                

            if (linkExists)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.DuplicateRecord };
            }

            device.DeviceParts.Add(new DevicePart
            {
                DeviceId = device.Id,
                PartId = partId
            });
            
            await this.deviceRepository.SaveChangesAsync();

            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }

        public async Task<ServiceResponse> RemovePartAsync(int deviceId, int partId)
        {
            if (deviceId <= 0)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            if (partId <= 0)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            var deviceExists = await this.deviceRepository
                .AnyAsync(d => d.Id == deviceId);

            var partExists = await this.partRepository
                .AnyAsync(p => p.Id == partId);

           

            var device = await this.deviceRepository.GetByIdAsync(deviceId);

            var linkExists = device.DeviceParts.FirstOrDefault(dp => dp.Part.Id == partId);



            device.DeviceParts.Remove(linkExists);
            

            await this.deviceRepository.SaveChangesAsync();

            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }
        public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await manufacturerRepository.CountAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing a part type.");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default, "Възникна грешка при изтриването на производителя.");
            }

        }

    }
}

