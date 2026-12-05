namespace ElectroParts.Services.Core.Services
{
    using ElectroParts.Data.Context;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Part.Request;
    using ElectroParts.Services.Core.Data.Part.Response;
    using ElectroParts.Services.Core.Data.Device.Response;
    using Microsoft.EntityFrameworkCore;
    using ElectroParts.Services.Core.Data.Common;

    public class PartService : IPartService
    {
        private readonly ElectroPartsDbContext dbContext;

        public PartService(ElectroPartsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResponse<IEnumerable<GetPartsResponseData>>> GetAllAsync(
            GetPartsRequestData requestData)
        {        

            if (requestData == null)
            {
                return new ServiceResponse<IEnumerable<GetPartsResponseData>>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            if (requestData.SkipEntries < 0)
            {
                return new ServiceResponse<IEnumerable<GetPartsResponseData>>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            if (requestData.TakeEntries <= 0)
            {
                return new ServiceResponse<IEnumerable<GetPartsResponseData>>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            var data = await this.dbContext.Parts
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Skip(requestData.SkipEntries)
                .Take(requestData.TakeEntries)
                .Select(p => new GetPartsResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    PartTypeName = p.PartType.Name,
                    ManufacturerId = p.ManufacturerId,
                    ManufacturerName = p.Manufacturer.Name,
                    ShortDescription = p.ShortDescription
                })
                .ToArrayAsync();

            return new ServiceResponse<IEnumerable<GetPartsResponseData>>
            {
                Status = ServiceResponseStatus.Success,
                Data = data
            };
        }

        public async Task<ServiceResponse<GetPartDetailsResponseData?>> GetDetailsAsync(
            GetPartDetailsRequestData requestData)
        {            

            if (requestData == null)
            {
                return new ServiceResponse<GetPartDetailsResponseData?>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            if (requestData.Id <= 0)
            {
                return new ServiceResponse<GetPartDetailsResponseData?>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            return new ServiceResponse<GetPartDetailsResponseData?>
            {
                Status = ServiceResponseStatus.Success,
                Data = await this.dbContext.Parts
                    .Where(p => p.Id == requestData.Id)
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
                        Devices = this.dbContext.DeviceParts
                        .Where(dp => dp.PartId == p.Id)
                        .Select(dp => new DeviceReferenceResponseData
                        {
                            Id = dp.DeviceId,
                            Name = dp.Device.Name
                        })
                        .ToArray()
                    })
                .FirstOrDefaultAsync()
            };
        }

        public async Task<ServiceResponse<GetPartCreateDataResponseData>> GetPartCreateDataAsync()
        {            
            var responseData = new GetPartCreateDataResponseData
            {
                Manufacturers = await this.dbContext.Manufacturers
                    .AsNoTracking()
                    .Select(m => new ManufacturerResponseData
                    {
                        Id = m.Id,
                        Name = m.Name
                    })
                    .ToArrayAsync(),
                PartTypes = await this.dbContext.PartTypes
                    .AsNoTracking()
                    .Select(pt => new PartTypeResponseData
                    {
                        Id = pt.Id,
                        Name = pt.Name
                    })
                    .ToArrayAsync()
            };

            return new ServiceResponse<GetPartCreateDataResponseData>
            {
                Status = ServiceResponseStatus.Success,
                Data = responseData
            };
        }

        public async Task<ServiceResponse> AddAsync(AddPartRequestData requestData)
        {
           
            if (requestData == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
                
            }

            var part = new ElectroParts.Data.Models.Part
            {
                Name = requestData.Name,
                PartTypeId = requestData.PartTypeId,
                ManufacturerId = requestData.ManufacturerId,
                ShortDescription = requestData.ShortDescription,
                Description = requestData.Description,
                CreatedOn = DateTime.UtcNow,
                CreatedByUserId = requestData.UserId
            };

            await this.dbContext.Parts.AddAsync(part);
            await this.dbContext.SaveChangesAsync();
            return new ServiceResponse
                                    {
                                        Status = ServiceResponseStatus.Success
                                    };
        }

    }
}
