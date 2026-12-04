namespace ElectroParts.Services.Core.Manufacturer
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Models;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Manufacturer.Request;
    using ElectroParts.Services.Core.Data.Manufacturer.Response;
    using Microsoft.EntityFrameworkCore;
    using ElectroParts.Services.Core.Data.Common;

    public class ManufacturerService : IManufacturerService
    {
        private readonly ElectroPartsDbContext dbContext;

        public ManufacturerService(ElectroPartsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResponse<IEnumerable<GetManufacturersResponseData>>> GetAllAsync(
            GetManufacturersRequestData requestData)
        {          
            if (requestData == null)
            {   return new ServiceResponse<IEnumerable<GetManufacturersResponseData>>
                { 
                    Status = ServiceResponseStatus.InvalidInput
                };               
            }

            if (requestData.SkipEntries < 0)
            {
                return new ServiceResponse<IEnumerable<GetManufacturersResponseData>>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            if (requestData.TakeEntries <= 0)
            {
                return new ServiceResponse<IEnumerable<GetManufacturersResponseData>>
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }
            
            var data = await dbContext.Manufacturers
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .Skip(requestData.SkipEntries)
                .Take(requestData.TakeEntries)
                .Select(m => new GetManufacturersResponseData
                {
                    Id = m.Id,
                    Name = m.Name,
                    Address = m.Address,
                    Url = m.Url
                })
                .ToArrayAsync();
            return  new ServiceResponse<IEnumerable<GetManufacturersResponseData>>
                        {
                            Status = ServiceResponseStatus.Success,
                Data = data
                        };
        }

        //
        //TODO:For future implementation of pagination, we can use the following code snippet to get the data from the database.
        //            .Skip(requestData.SkipEntries)
        //            .Take(requestData.TakeEntries)
        //            .Select(m => new GetManufacturersResponseData
        //            {
        //                Id = m.Id,
        //                Name = m.Name,
        //                Address = m.Address,
        //                Url = m.Url
        //            })
        //            .ToArrayAsync();
        //    }
        //}

        public async Task<ServiceResponse> AddAsync(AddManufacturerRequestData requestData)
        {
            
            if (requestData == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.InvalidInput
                };
            }

            var manufacturer = new Manufacturer
            {
                Name = requestData.Name,
                Address = requestData.Address,
                Url = requestData.Url
            };

            await dbContext.Manufacturers.AddAsync(manufacturer);
            await dbContext.SaveChangesAsync();
            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }
    }
}