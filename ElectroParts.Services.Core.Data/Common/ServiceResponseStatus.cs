namespace ElectroParts.Services.Core.Data.Common
{
    public enum ServiceResponseStatus
    {
        Success = 0,
        NotFound = 1 << 0,
        NotEntries= 1 << 1,
        InvalidInput = 1 << 2,
        ValidationError = 1 << 3,
        DuplicateRecord = 1 << 4,
        Conflict = 1 << 5,
        InvalidOperation = 1 << 6,
        GeneralError = 1 << 7
    }
}
