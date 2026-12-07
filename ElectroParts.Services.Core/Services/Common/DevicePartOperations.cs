
using ElectroParts.Data.Models;
using ElectroParts.Data.Repository.Contracts;
using ElectroParts.Services.Core.Contracts.Common;
using ElectroParts.Services.Core.Data.Common;
using ElectroParts.Services.Core.Data.Common.Request;
using ElectroParts.Services.Core.Data.Device.Request;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static ElectroParts.Services.Core.Utilities.Common.ServiceResponseBuilder;

namespace ElectroParts.Services.Core.Services.Common
{
    public class DevicePartOperations: IDevicePartOperations
    {
        private readonly IPartRepository partRepository;        
        private readonly IDeviceRepository deviceRepository;
        private readonly ILogger<DevicePartOperations> logger;

        public DevicePartOperations(IDeviceRepository deviceRepository,
                                    IPartRepository partRepository,
                                    ILogger<DevicePartOperations> logger)
        {
            this.partRepository = partRepository;
            this.deviceRepository = deviceRepository;
            this.logger = logger;
        }

        public async Task<ServiceResponse> AddPartToDeviceAsync(AddPartToDeviceRequestData requestData)
        {
            if (requestData.DeviceId <= 0)
            {
                return CreateResponse(ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на устройство.");
            }

            if (requestData.PartId <= 0)
            {
                return CreateResponse(ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на част.");
            }
            try
            {
                if (!await this.partRepository.AnyAsync(p => p.Id == requestData.PartId))
                {
                    return CreateResponse(ServiceResponseStatus.InvalidInput, "Няма част с този идентификатор.");
                }

                var device = await this.deviceRepository
                     .GetAll()
                     .Include(d => d.DeviceParts)
                     .FirstOrDefaultAsync(d => d.Id == requestData.DeviceId);

                if (device == null)
                {
                    return CreateResponse(
                        ServiceResponseStatus.NotFound,
                        "Няма устройство с този идентификатор.");
                }

                if (device.DeviceParts.Any(dp => dp.PartId == requestData.PartId))
                {
                    return CreateResponse(
                        ServiceResponseStatus.DuplicateRecord,
                        "Частта вече е свързана с устройството.");
                }

                device.DeviceParts.Add(new DevicePart
                {
                    DeviceId = device.Id,
                    PartId = requestData.PartId
                });

                await this.deviceRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while adding a part to the device.");
                return CreateResponse
                    (ServiceResponseStatus.GeneralError, "Възникна грешка при добавянето на част към устроството.");
            }//End of catch block
        }//End of AddPartToDeviceAsync method

        public async Task<ServiceResponse> RemovePartFromDeviceAsync(RemovePartFromDeviceRequestData requestData)
        {
            if (requestData.DeviceId <= 0)
            {
                return CreateResponse(ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на устройство.");
            }

            if (requestData.PartId <= 0)
            {
                return CreateResponse(ServiceResponseStatus.InvalidInput, "Невалиден идентификатор на част.");
            }

            try
            {
                var device = await this.deviceRepository
                                        .GetAll()
                                        .Include(d => d.DeviceParts)
                                        .FirstOrDefaultAsync(d => d.Id == requestData.DeviceId);
                if (device == null)
                {
                    return CreateResponse(ServiceResponseStatus.NotFound, "Няма устройство с този идентификатор.");
                }

                var devicePart = device.DeviceParts
                                       .FirstOrDefault(dp => dp.PartId == requestData.PartId); ;
                if (devicePart == null)
                {
                    return CreateResponse(ServiceResponseStatus.NotFound, "Няма такава част към това устройство.");
                }

                device.DeviceParts.Remove(devicePart);
                await this.deviceRepository.SaveChangesAsync();
                return CreateResponse(ServiceResponseStatus.Success);
            }//End of try block
            catch (Exception ex)
            {
                this.logger.LogError(ex, "An error occurred while removing a part from the device.");
                return CreateResponse
                    (ServiceResponseStatus.GeneralError, "Възникна грешка при изтриването на част от устройстваото.");
            }//End of catch block
        }//End of RemovePartFromDeviceAsync method


    }
}
