namespace ElectroParts.Services.Core.Data.Manufacturer.Request
{
    using ElectroParts.Common;
    using System.ComponentModel.DataAnnotations;

    public class GetManufacturersRequestData
    {
        [Range(1, ApplicationConstants.MaxPageNumber, ErrorMessage = "Номерът на страницата трябва да бъде между 1 и {1}")]
        public int Page { get; set; }
            = ApplicationConstants.DefaultPageNumber;
        [Range(1, ApplicationConstants.MaxTakeEntriesPerPage, ErrorMessage = "Заявените записи трябва да бъдат между 1 и {1}")]
        public int TakeEntries { get; set; }
            = ApplicationConstants.DefaultTakeEntries;
    }
}