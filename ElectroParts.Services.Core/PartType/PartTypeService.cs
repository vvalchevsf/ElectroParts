namespace ElectroParts.Services.Core.PartType
{
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.PartType.Request;
    using ElectroParts.Services.Core.Data.PartType.Response;
    using ElectroParts.Data.Repository.Contracts;
    using Microsoft.EntityFrameworkCore;
    using ElectroParts.Data.Models;
    using ElectroParts.Services.Core.Data.Common;

    public class PartTypeService : IPartTypeService
    {
        //private readonly ElectroPartsDbContext dbContext;
        private readonly IPartTypeRepository partTypeRepository;
        public PartTypeService(IPartTypeRepository partTypeRepository)
        {
            this.partTypeRepository = partTypeRepository;
        }

        public async Task<ServiceResponse<IEnumerable<GetPartTypesResponseData>>> GetAllAsync()
        {
            var partTypes = await this.partTypeRepository.AllAsNoTracking()
                .OrderBy(pt => pt.Id)
                .Select(pt => new GetPartTypesResponseData
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToArrayAsync();

            return new ServiceResponse<IEnumerable<GetPartTypesResponseData>>
            {
                Data = partTypes,
                Status = ServiceResponseStatus.Success
            };
        }
    

         public async Task<ServiceResponse> AddAsync(AddPartTypeRequestData request)
        {
            
            var name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            var exists = await this.partTypeRepository.AnyAsync(name);

            if (exists)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.DuplicateRecord
                };
            }
            
            var partType = new PartType
            {
                Name = name
            };

            await this.partTypeRepository.AddAsync(partType);
            await this.partTypeRepository.SaveChangesAsync();

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }
    } 
}

