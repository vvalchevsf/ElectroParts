namespace ElectroParts.Services.Core.Services
{
    using ElectroParts.Data.Models;
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Common;
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Services.Core.Data.Manufacturer.Response;    
    using ElectroParts.Services.Core.Utilities.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System.ComponentModel.DataAnnotations;  
    using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;

    public class ManufacturerService : IManufacturerService
    {
        private readonly IManufacturerRepository manufacturerRepository;
        private readonly IDeviceRepository deviceRepository;
        private readonly IPartRepository partRepository;
        private readonly ILogger<ManufacturerService> logger;


        public ManufacturerService(IManufacturerRepository manufacturerRepository,
                                   IDeviceRepository deviceRepository, 
                                   IPartRepository partRepository, 
                                   ILogger<ManufacturerService> logger)
        {
            this.manufacturerRepository = manufacturerRepository;
            this.deviceRepository = deviceRepository;
            this.partRepository = partRepository;
            this.logger = logger;
        }//End of constructor

        public async Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllAsync()
        {
            var data = await manufacturerRepository.GetAllAsNoTracking()
                .OrderBy(m => m.Id)
                .Select(m => new GetManufacturersResponseData
                {
                    Id = m.Id,
                    Name = m.Name,
                    Address = m.Address,
                    Url = m.Url
                })
                .ToArrayAsync();
            return CreateResponse<IEnumerable<GetManufacturersResponseData>>(ServiceResponseStatus.Success, data, "");

        }//End of GetAllAsync method

        public async Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllByPageAsync(GetManufacturersRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse<IEnumerable<GetManufacturersResponseData>>(
                    ServiceResponseStatus.ValidationError, null, validationResults);
            }

            int skipEntries = (requestData.Page - 1) * requestData.TakeEntries;
            try
            {
                int entries = await manufacturerRepository.CountEntriesAsync();
                
                if (entries == 0)
                {
                    return CreateResponse<IEnumerable<GetManufacturersResponseData>>(
                                        ServiceResponseStatus.NotEntries, Array.Empty<GetManufacturersResponseData>(), "Няма намерени записи");
                }

                if (skipEntries >= entries)
                {
                    return CreateResponse<IEnumerable<GetManufacturersResponseData>>(ServiceResponseStatus.InvalidInput, null, 
                        "Невалиден номер на страница.");
                }

                var responseData = await manufacturerRepository
                    .GetAllAsNoTracking()
                    .OrderBy(m => m.Id)
                    .Skip(skipEntries)
                    .Take(requestData.TakeEntries)
                    .Select(m => new GetManufacturersResponseData
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Address = m.Address,
                        Url = m.Url
                    })
                    .ToArrayAsync();                
                return CreateResponse<IEnumerable<GetManufacturersResponseData>>(ServiceResponseStatus.Success, responseData);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while retrieving manufacturers.");
                return CreateResponse<IEnumerable<GetManufacturersResponseData>>
                    (ServiceResponseStatus.GeneralError, null, "Възникна грешка при извличането на производители.");
            }//End of catch block            
        }//End of GetAllByPageAsync method



        public async Task<ServiceResponse> AddAsync(AddManufacturerRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse(ServiceResponseStatus.ValidationError, validationResults);
            }

            try
            {

                var name = requestData.Name.Trim();
                if (await this.manufacturerRepository.AnyAsync(m=>m.Name.ToLower()==name.ToLower()))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува производител със същото име.");
                }

                var manufacturer = new Manufacturer
                {
                    Name = name,
                    Address = requestData.Address,
                    Url = requestData.Url
                };

                await this.manufacturerRepository.AddAsync(manufacturer);
                await this.manufacturerRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);

            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a new manufacturer.");
                return CreateResponse(
                    ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на нов производител.");
            }//End of catch block
        }//End of AddAsync method

        public async Task<ServiceResponse> UpdateAsync(UpdateManufacturerRequestData requestData)
        {
            ICollection<ValidationResult> validationResults = new List<ValidationResult>();
            if (!BasicModelValidator.IsValid(requestData, validationResults))
            {
                return CreateResponse(
                    ServiceResponseStatus.ValidationError, validationResults);
            }

            if (requestData.Id <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на производител.");
            }

            try
            {
                var name = requestData.Name.Trim();
                Manufacturer? manufacturer = await this.manufacturerRepository.GetAll().FirstOrDefaultAsync(d => d.Id == requestData.Id); ;

                if (manufacturer == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Производителят не е намерен.");
                }

                if (await this.manufacturerRepository.AnyAsync(m=>m.Id!=manufacturer.Id&&m.Name.ToLower()==name.ToLower()))                    
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord, "Вече съществува друг производител със същото име.");
                }

                manufacturer.Name = name;
                manufacturer.Address = requestData.Address;
                manufacturer.Url = requestData.Url;

                this.manufacturerRepository.Update(manufacturer);
                await this.manufacturerRepository.SaveChangesAsync();

                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while updating a manufacturer.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при актуализирането на производителя.");
            }//End of catch block
        }//End of UpdateAsync method
    
    public async Task<ServiceResponse> RemoveAsync(int manufacturerId)
        {
            if (manufacturerId <= 0)
            {
                return CreateResponse(
                    ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на производител.");
            }

            try
            {
                Manufacturer? manufacturer = await this.manufacturerRepository.GetAll().FirstOrDefaultAsync(d => d.Id == manufacturerId); ;

                if (manufacturer == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound, "Производителят не е намерен.");
                }

                if (await this.partRepository.AnyAsync(p => p.ManufacturerId == manufacturerId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.Conflict, "Производителят не може да бъде изтрит, защото е свързан със съществуващи части.");
                }
                if (await this.deviceRepository.AnyAsync(d=>d.ManufacturerId==manufacturerId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.Conflict, "Производителят не може да бъде изтрит, защото е свързан със съществуващи устройства.");
                }


                this.manufacturerRepository.Remove(manufacturer);
                await this.manufacturerRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing a manufacturer.");
                return CreateResponse(ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на производителя.");
            }//End of catch block
        }//End of RemoveAsync method

        public async Task<ServiceResponse<int>> GetEntriesCountAsync()
        {
            try
            {
                int count = await this.manufacturerRepository.CountEntriesAsync();
                return CreateResponse<int>(ServiceResponseStatus.Success, count);
            }//End of try block
            catch (Exception ex) 
            {
                this.logger.LogError(ex, "An error occurred while retrieving the number of manufacturers.");
                return CreateResponse<int>(ServiceResponseStatus.GeneralError,default, "Възникна грешка при извличането на броя производители.");
            }//End of catch block
        }//End of GetEntriesCountAsync method
    } 
}