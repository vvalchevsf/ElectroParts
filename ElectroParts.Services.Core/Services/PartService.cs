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
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Part.Response;
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;   
    using System.ComponentModel.DataAnnotations;   
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;
    
    

    public class PartService : IPartService
    {
        
        private readonly IPartRepository partRepository;
        private readonly IPartTypeRepository partTypeRepository;
        private readonly IManufacturerRepository manufacturerRepository;        
        private readonly IDevicePartOperations devicePartOperations;
        private readonly ILogger<PartService> logger;        

        public PartService(IPartRepository partRepository,
                           IPartTypeRepository partTypeRepository,
                           IManufacturerRepository manufacturerRepository,
                           IDevicePartOperations devicePartOperations,
                           ILogger<PartService> logger)
        {            
            this.partRepository= partRepository;
            this.partTypeRepository= partTypeRepository;
            this.manufacturerRepository = manufacturerRepository;            
            this.devicePartOperations= devicePartOperations;
            this.logger = logger;
        }


        public async Task<ServiceResponse<GetPartsPageResponseData>> GetAllByPageAsync(
            GetPartsRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();

            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse<GetPartsPageResponseData>(
                    ServiceResponseStatus.ValidationError, null, validationResults);
            }

            int skipEntries = (requestData.Page - 1) * requestData.TakeEntries;

            try
            {
                var query = this.partRepository.GetAllAsNoTracking();

                if (!string.IsNullOrWhiteSpace(requestData.SearchTerm))
                {
                    string searchTerm = requestData.SearchTerm.Trim().ToLower();

                    query = query.Where(p =>
                        p.Name.ToLower().Contains(searchTerm) ||
                        (p.ShortDescription != null &&
                         p.ShortDescription.ToLower().Contains(searchTerm)));
                }

                if (requestData.PartTypeId > 0)
                {
                    query = query.Where(p => p.PartTypeId == requestData.PartTypeId);
                }

                int entries = await query.CountAsync();

                var responseData = new GetPartsPageResponseData
                {
                    TotalEntries = entries
                };

                if (entries == 0)
                {
                    return CreateResponse<GetPartsPageResponseData>(
                        ServiceResponseStatus.NotEntries,
                        responseData,
                        "Няма намерени записи");
                }

                if (skipEntries >= entries)
                {
                    return CreateResponse<GetPartsPageResponseData>(
                        ServiceResponseStatus.InvalidInput,
                        responseData,
                        "Невалиден номер на страница.");
                }

                responseData.Parts = await query
                    .OrderBy(p => p.Name.ToLower())
                    .ThenBy(p => p.Id)
                    .Skip(skipEntries)
                    .Take(requestData.TakeEntries)
                    .Select(p => new GetPartResponseData
                    {
                        Id = p.Id,
                        Name = p.Name,
                        PartTypeName = p.PartType.Name,
                        ManufacturerId = p.ManufacturerId,
                        ManufacturerName = p.Manufacturer.Name,
                        ShortDescription = p.ShortDescription
                    })
                    .ToArrayAsync();

                return CreateResponse<GetPartsPageResponseData>(
                    ServiceResponseStatus.Success, responseData);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving parts.");

                return CreateResponse<GetPartsPageResponseData>(
                    ServiceResponseStatus.GeneralError,
                    null,
                    "Възникна грешка при извличането на части.");
            }//End of catch block 
        }//End of GetAllByPageAsync method



        public async Task<ServiceResponse<GetPartDetailsResponseData?>> GetDetailsAsync(int partId)
        {
            if (partId <= 0)
            {
                return CreateResponse<GetPartDetailsResponseData?>(
                                 ServiceResponseStatus.InvalidInput, null, "Невалиден идентификатор на част.");
            }

            try
            {
                var partDetails = await this.partRepository
                                               .GetAllAsNoTracking()
                                               .Where(p => p.Id == partId)
                                               .Select(p => new GetPartDetailsResponseData
                                               {
                                                   Id = p.Id,
                                                   Name = p.Name,
                                                   PartTypeName = p.PartType.Name,
                                                   ManufacturerId = p.ManufacturerId,
                                                   ManufacturerName = p.Manufacturer.Name,
                                                   ShortDescription = p.ShortDescription,
                                                   Description = p.Description,
                                                   CreatedOn = p.CreatedOn,
                                                   Devices = p.DeviceParts                                                            
                                                               .Select(dp => new DeviceReferenceResponseData
                                                                   {
                                                                       Id = dp.DeviceId,
                                                                       Name = dp.Device.Name
                                                                   })
                                                               .ToArray()
                                               })
                                               .FirstOrDefaultAsync();
                if (partDetails == null)
                {
                    return CreateResponse<GetPartDetailsResponseData?>(
                                 ServiceResponseStatus.NotFound, null, "Частта не е намерена.");
                }

                return CreateResponse<GetPartDetailsResponseData?>(ServiceResponseStatus.Success, partDetails);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving part.");
                return CreateResponse<GetPartDetailsResponseData?>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на част.");
            }//End of catch block
        }//End of GetDetailsAsync method
               
        public async Task<ServiceResponse> AddAsync(AddPartRequestData requestData, string userId)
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
                if (await partRepository.AnyAsync(d => d.Name.ToLower() == requestData.Name.ToLower()
                                                           && d.ManufacturerId == requestData.ManufacturerId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува такaва част.");
                }

                if (!await partTypeRepository.AnyAsync(dt => dt.Id == requestData.PartTypeId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма тип част с този идентификатор.");
                }

                if (!await manufacturerRepository.AnyAsync(m => m.Id == requestData.ManufacturerId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма производител с този идентификатор.");
                }

                var part = new Part
                {
                    Name = requestData.Name,
                    PartTypeId = requestData.PartTypeId,
                    ManufacturerId = requestData.ManufacturerId,
                    ShortDescription = requestData.ShortDescription,
                    Description = requestData.Description,
                    CreatedOn = DateTime.UtcNow,
                    CreatedByUserId = userId
                };

                await this.partRepository.AddAsync(part);
                await this.partRepository.SaveChangesAsync();
                return new ServiceResponse { Status = ServiceResponseStatus.Success };
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a new part.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на нова част.");

            }//End of catch block
        }//End of AddAsync method

        public async Task<ServiceResponse> UpdateAsync(UpdatePartRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            try
            {
                var part = await partRepository.GetAll().FirstOrDefaultAsync(p => p.Id == requestData.Id);

                if (part == null)
                {
                    return CreateResponse(ServiceResponseStatus.NotFound, "Частта не е намерена.");
                }
                if (await partRepository.AnyAsync(d => d.Id != requestData.Id
                                                         && d.Name.ToLower() == requestData.Name.ToLower()
                                                         && d.ManufacturerId == requestData.ManufacturerId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува такава част.");
                }

                if (!await partTypeRepository.AnyAsync(dt => dt.Id == requestData.PartTypeId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма тип част с този идентификатор.");
                }

                if (!await manufacturerRepository.AnyAsync(m => m.Id == requestData.ManufacturerId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма производител с този идентификатор.");
                }

                part.Name = requestData.Name;
                part.PartTypeId = requestData.PartTypeId;
                part.ManufacturerId = requestData.ManufacturerId;
                part.ShortDescription = requestData.ShortDescription;
                part.Description = requestData.Description;                
                                
                await this.partRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);

            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while updating a part.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при актуализирането на тази част.");
            }//End of catch block
        }//End of UpdateAsync method

        public async Task<ServiceResponse> RemoveAsync(int removeId)
        {
            if (removeId <= 0)
            {
                return CreateResponse(
                                 ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на част.");
            }


            try
            {
                var partDelete = await this.partRepository.GetAll().FirstOrDefaultAsync(d => d.Id == removeId); 
                if (partDelete == null)
                {
                    return CreateResponse(
                                 ServiceResponseStatus.NotFound, "Частта не е намерена.");
                }


                partRepository.Remove(partDelete);
                await partRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing part.");
                return CreateResponse
                    (ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на тази част.");
            }//End of catch block
        }//End of RemoveAsync( method

        public async Task<ServiceResponse<GetPartCreateDataResponseData>> GetPartCreateDataAsync()
        {
            try
            {
                var responseData = new GetPartCreateDataResponseData
                {
                    Manufacturers = await this.manufacturerRepository
                    .GetAllAsNoTracking()
                    .Select(m => new ManufacturerResponseData
                    {
                        Id = m.Id,
                        Name = m.Name
                    })
                    .ToArrayAsync(),
                    PartTypes = await this.partTypeRepository
                    .GetAllAsNoTracking()
                    .Select(pt => new PartTypeResponseData
                    {
                        Id = pt.Id,
                        Name = pt.Name
                    })
                    .ToArrayAsync()
                };
                return CreateResponse<GetPartCreateDataResponseData>(ServiceResponseStatus.Success, responseData);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving manufacturers and part types..");
                return CreateResponse<GetPartCreateDataResponseData>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на производители и типове части");
            }//End of catch block
        }//End of GetPartCreateDataAsync method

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
                int count = await partRepository.CountEntriesAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of registered parts..");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default,
                    "Възникна грешка при извличането на броя записани части.");
            }//End of catch block
        }//End of GetEntriesCountAsync method
    }
}

