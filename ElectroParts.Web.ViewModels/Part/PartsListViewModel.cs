namespace ElectroParts.Web.ViewModels.Part
{
    using Microsoft.AspNetCore.Mvc.Rendering;
    public class PartsListViewModel
    {
        public IEnumerable<PartListViewModel> Parts { get; set; }
           = new List<PartListViewModel>();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TakeEntries { get; set; }

        public int TotalEntries { get; set; }

        public string? SearchTerm { get; set; }

        public int PartTypeId { get; set; }

        public IEnumerable<SelectListItem> PartTypes { get; set; }
            = new List<SelectListItem>();
    }
}
