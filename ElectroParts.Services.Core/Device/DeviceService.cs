namespace ElectroParts.Services.Core.Device
{
    using ElectroParts.Data.Context;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Data.Device.Request;
    using ElectroParts.Services.Core.Data.Device.Response;
    using Microsoft.EntityFrameworkCore;
    using ElectroParts.Data.Models;
    using ElectroParts.Services.Core.Data.Common;


    public class DeviceService : IDeviceService
    {
        private readonly ElectroPartsDbContext dbContext;

        public DeviceService(ElectroPartsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResponse<IEnumerable<GetDevicesResponseData>>> GetAllAsync(
            GetDevicesRequestData requestData)
        {            
            if (requestData == null)
            {  
                return new ServiceResponse<IEnumerable<GetDevicesResponseData>> { Status = ServiceResponseStatus.InvalidInput};
            }

            if (requestData.SkipEntries < 0)
            {
                return new ServiceResponse<IEnumerable<GetDevicesResponseData>> { Status = ServiceResponseStatus.InvalidInput};
            }

            if (requestData.TakeEntries <= 0)
            {
                return new ServiceResponse<IEnumerable<GetDevicesResponseData>> { Status = ServiceResponseStatus.InvalidInput};
            }
            var data = await dbContext.Devices
               .AsNoTracking()
               .OrderBy(d => d.Id)
               .Skip(requestData.SkipEntries)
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
        }

        public async Task<ServiceResponse<GetDeviceDetailsResponseData?>> GetDetailsAsync(
            GetDeviceDetailsRequestData requestData)
        {
           if (requestData == null)
            {                
                return new ServiceResponse<GetDeviceDetailsResponseData?> { Status =ServiceResponseStatus.InvalidInput  };
            }

            if (requestData.Id <= 0)
            {
                return new ServiceResponse<GetDeviceDetailsResponseData?> { Status = ServiceResponseStatus.InvalidInput };
            }

            var deviceDetails = await dbContext.Devices
                .AsNoTracking()
                .Where(d => d.Id == requestData.Id)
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
                    Parts = dbContext.DeviceParts
                                .Where(dp => dp.DeviceId == d.Id)
                                .Select(dp => new PartReferenceResponseData
                                {
                                    Id = dp.PartId,
                                    Name = dp.Part.Name
                                })
                                .ToArray()
                })
                .FirstOrDefaultAsync();
           

            return new ServiceResponse<GetDeviceDetailsResponseData?> { Status = ServiceResponseStatus.Success, Data = deviceDetails };
        }


        public async Task<ServiceResponse> AddAsync(AddDeviceRequestData requestData, string? userId)
        {
          
            if (requestData == null)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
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

            await this.dbContext.Devices.AddAsync(device);
            await this.dbContext.SaveChangesAsync();
            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }

        public async Task<ServiceResponse> UpdateAsync( int id,
                                            UpdateDeviceRequestData requestData)
        {
            var serviceStatusResponseModel = new ServiceResponse()
            { Status = ServiceResponseStatus.Success };

            if (requestData == null)
            {
                serviceStatusResponseModel.Status = ServiceResponseStatus.InvalidInput;
                return serviceStatusResponseModel;
                        }

            if (id <= 0)
            {
                serviceStatusResponseModel.Status = ServiceResponseStatus.InvalidInput;
                return serviceStatusResponseModel;
            }

            var device = await this.dbContext.Devices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                serviceStatusResponseModel.Status = ServiceResponseStatus.NotFound;
                return serviceStatusResponseModel;
            }

            device.Name = requestData.Name;
            device.Model = requestData.Model;
            device.DeviceTypeId = requestData.DeviceTypeId;
            device.ManufacturerId = requestData.ManufacturerId;
            device.Description = requestData.Description;

            await this.dbContext.SaveChangesAsync();

            return serviceStatusResponseModel;
        }

        public async Task<ServiceResponse> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.InvalidInput };
            }

            var device = await this.dbContext.Devices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.NotFound };
            }

            this.dbContext.Devices.Remove(device);

            await this.dbContext.SaveChangesAsync();

            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }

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

            var deviceExists = await this.dbContext.Devices
                .AnyAsync(d => d.Id == deviceId);

            var partExists = await this.dbContext.Parts
                .AnyAsync(p => p.Id == partId);

            if (!deviceExists || !partExists)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.NotFound };
            }

            var linkExists = await this.dbContext.DeviceParts
                .AnyAsync(dp => dp.DeviceId == deviceId && dp.PartId == partId);

            if (linkExists)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.DuplicateRecord };
            }

            await this.dbContext.DeviceParts.AddAsync(
                new ElectroParts.Data.Models.DevicePart
                {
                    DeviceId = deviceId,
                    PartId = partId
                });

            await this.dbContext.SaveChangesAsync();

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
            

            var link = await this.dbContext.DeviceParts
                .FirstOrDefaultAsync(
                    dp => dp.DeviceId == deviceId && dp.PartId == partId);

            if (link == null)
            {
                return new ServiceResponse { Status = ServiceResponseStatus.NotFound };
            }

            this.dbContext.DeviceParts.Remove(link);

            await this.dbContext.SaveChangesAsync();

            return new ServiceResponse { Status = ServiceResponseStatus.Success };
        }
    }
}

