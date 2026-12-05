namespace ElectroParts.Common
{    
    public static class ServiceConstants
    {
        public static class PartType
        {
            //Maximum number of part types allowed in the system
            //TODO:Createing groupe of types for the parts and devices, so we can have more than 100 types in the future
            public const int MaxAvailablePartTypes = 100;
        }

        public static class DeviceType
        {
            //Maximum number of device types allowed in the system
            //TODO:Implement groupe of types for the parts and devices, so we can have more than 50 types in the future
            public const int MaxAvailableDeviceTypes = 50;
        }  
       


    }
}
