namespace ElectroParts.Services.Core.Data.User.Response
{
    public class GetUsersResponseData
    {
        public string Id { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public IEnumerable<string> Roles { get; set; } = new List<string>();
    }
}
