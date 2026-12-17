namespace ElectroParts.Web.ViewModels.User
{
    public class UsersListViewModel
    {
        public IEnumerable<UserListViewModel> Users { get; set; } = new List<UserListViewModel>();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TakeEntries { get; set; }

        public int TotalEntries { get; set; }

        public string CurrentUserId { get; set; } = null!;
    }
}
