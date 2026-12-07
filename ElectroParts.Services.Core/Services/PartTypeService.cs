namespace ElectroParts.Services.Core.Services
{
    using ElectroParts.Data.Models;    
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.PartType.Request;
    using ElectroParts.Services.Core.Data.PartType.Response;
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;
    using static ElectroParts.Common.ServiceConstants.PartType;
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;

    public class PartTypeService : IPartTypeService
    {
        private readonly IPartTypeRepository partTypeRepository;
        private readonly IPartRepository partRepository;
        private readonly ILogger<PartTypeService> logger;

        public PartTypeService(IPartTypeRepository partTypeRepository, IPartRepository partRepository, ILogger<PartTypeService> logger)
        {
            this.partTypeRepository = partTypeRepository;
            this.partRepository = partRepository;
            this.logger = logger;
        }//End of constructor

        public async Task<ServiceResponse<IEnumerable<GetPartTypesResponseData>>> GetAllAsync()
        {
            try
            {
                IEnumerable<GetPartTypesResponseData> partTypes = await this.partTypeRepository.GetAllAsNoTracking()
                    .OrderBy(pt => pt.Id)
                    .Select(pt => new GetPartTypesResponseData
                    {
                        Id = pt.Id,
                        Name = pt.Name
                    })
                    .ToArrayAsync();
                return CreateResponse<IEnumerable<GetPartTypesResponseData>>
                    (ServiceResponseStatus.Success, partTypes);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving part types.");
                return CreateResponse<IEnumerable<GetPartTypesResponseData>>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на типове части.");

            }//End of catch block
        }//End of GetAllAsync method

        public async Task<ServiceResponse> AddAsync(AddPartTypeRequestData request)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(request, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            try
            {
                if (await this.partTypeRepository.CountEntriesAsync() >= MaxAvailablePartTypes)
                {
                    return CreateResponse(
                        ServiceResponseStatus.InvalidOperation, $"Не могат да се добавят повече от {MaxAvailablePartTypes} типа части.");
                }

                var name = request.Name.Trim();
                if (await this.partTypeRepository.AnyAsync(pt => pt.Name.ToLower() == name.ToLower()))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува тип част със същото име.");
                }

                var partType = new PartType
                {
                    Name = name
                };

                await this.partTypeRepository.AddAsync(partType);
                await this.partTypeRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a new part type.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на нов тип част.");
            }//End of catch block
        }//End of AddAsync method

        public async Task<ServiceResponse> UpdateAsync(UpdatePartTypeRequestData request)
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
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на тип част.");
            }

            try
            {
                var name = request.Name.Trim();
                PartType? partType = await this.partTypeRepository.GetAll().FirstOrDefaultAsync(d => d.Id == request.Id); 

                if (partType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Типът част не е намерен.");
                }

                if (name.Equals(partType.Name))//No changes needed, return success
                {
                    return CreateResponse(ServiceResponseStatus.Success);
                }

                if (await this.partTypeRepository.AnyAsync(pt => pt.Id != partType.Id && pt.Name.ToLower() == name.ToLower()))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува тип част със същото име.");
                }

                partType.Name = name;
                this.partTypeRepository.Update(partType);
                await this.partTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while updating a part type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при актуализирането на типа част.");
            }//End of catch block
        }//End of UpdateAsync method

        public async Task<ServiceResponse> RemoveAsync(int partTypeId)
        {
            if (partTypeId <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на тип част.");
            }

            try
            {
                PartType? partType = await this.partTypeRepository.GetAll().FirstOrDefaultAsync(d => d.Id == partTypeId);
                if (partType == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Типът част не е намерен.");
                }

                if (await this.partRepository.AnyAsync(p => p.PartTypeId == partTypeId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.Conflict, "Не може да се изтрие типът част, защото е свързан със съществуващи части.");
                }

                this.partTypeRepository.Remove(partType);
                await this.partTypeRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing a part type.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на типа част.");
            }//End of catch block
        }//End of RemoveAsync method
    
    public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await partTypeRepository.CountEntriesAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of registered part types.");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError, default,
                    "Възникна грешка при извличането на броя записани типове части.");
            }//End of catch block
        }//End of GetEntriesCountAsync method
    } 
}

