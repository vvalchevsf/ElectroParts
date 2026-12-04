namespace ElectroParts.Services.Core.DeviceType
{
    using ElectroParts.Data;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.DeviceType.Request;
    using ElectroParts.Services.Core.Data.DeviceType.Response;
    using Microsoft.EntityFrameworkCore;
    using ElectroParts.Data.Models;
    using ElectroParts.Services.Core.Data.Common;

    public class DeviceTypeService : IDeviceTypeService
    {
        private readonly ElectroPartsDbContext dbContext;

        public DeviceTypeService(ElectroPartsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResponse<IEnumerable<GetDeviceTypesResponseData>>> GetAllAsync()
        {
            var deviceTypes = await this.dbContext.DeviceTypes
                .OrderBy(dt => dt.Id)
                .Select(dt => new GetDeviceTypesResponseData
                {
                    Id = dt.Id,
                    Name = dt.Name
                })
                .ToArrayAsync();

            return new ServiceResponse<IEnumerable<GetDeviceTypesResponseData>>
            {
                Data = deviceTypes,
                Status = ServiceResponseStatus.Success                
            };
        }

        public async Task<ServiceResponse> AddAsync(AddDeviceTypeRequestData request)
        {           
            var name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            var exists = await this.dbContext.DeviceTypes
                .AnyAsync(dt => dt.Name == name);

            if (exists)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.DuplicateRecord};
            }

            var deviceType = new DeviceType
            {
                Name = name
            };

            await this.dbContext.DeviceTypes.AddAsync(deviceType);
            await this.dbContext.SaveChangesAsync();

            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }
    }
}
