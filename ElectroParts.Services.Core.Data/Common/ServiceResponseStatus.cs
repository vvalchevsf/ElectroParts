namespace ElectroParts.Services.Core.Data.Common
{
    public enum ServiceResponseStatus
    {
        Success = 0,
        NotFound = 1 << 0,
        InvalidInput = 1 << 1,
        ValidationError = 1 << 2,
        DuplicateRecord = 1 << 3,
        Conflict = 1 << 4,
        InvalidOperation = 1 << 5,
        GeneralError = 1 << 6
    }
}
