namespace ElectroParts.Infrastructure.Identity
{
    using Microsoft.AspNetCore.Identity;

    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
        "User",
        "Administrator"
    };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    IdentityResult result =
                        await roleManager.CreateAsync(new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role {role}: " +
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}
