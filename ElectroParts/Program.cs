namespace ElectroParts
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Repository;
    using ElectroParts.Data.Repository.Contracts;
    using ElectroParts.Infrastructure.Identity;
    using ElectroParts.Services.Core.Contracts;
    using ElectroParts.Services.Core.Contracts.Common;
    using ElectroParts.Services.Core.Services;
    using ElectroParts.Services.Core.Services.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;
    
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IDeviceService, DeviceService>();
            builder.Services.AddScoped<IPartService, PartService>();
            builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
            builder.Services.AddScoped<IPartTypeService, PartTypeService>();
            builder.Services.AddScoped<IDeviceTypeService, DeviceTypeService>();
            //Add Administration Area services to the container.
            builder.Services.AddScoped<IUsersService, UsersService>();

            // Add repositories to the container.
            builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
            builder.Services.AddScoped<IPartRepository, PartRepository>();
            builder.Services.AddScoped<IManufacturerRepository, ManufacturerRepository>();
            builder.Services.AddScoped<IPartTypeRepository, PartTypeRepository>();
            builder.Services.AddScoped<IDeviceTypeRepository, DeviceTypeRepository>();
            //--Common
            builder.Services.AddScoped<IDevicePartOperations, DevicePartOperations>();

            var connectionString = builder.Configuration.GetConnectionString("ElectroPartsDbContext")
                ?? throw new InvalidOperationException("Connection string 'ElectroPartsDbContext' not found.");
            builder.Services.AddDbContext<ElectroPartsDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Configuring Identity
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
                    {
                        ConfigureIdentityOptions(options, builder.Configuration);
                
                    }
              )
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ElectroPartsDbContext>();

            // Redirects unauthorized users to the custom 403 error page.
            builder.Services.ConfigureApplicationCookie(options =>            
                options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.Redirect( "/Home/Error?statusCode=403");
                        return Task.CompletedTask;
                    }
            );

            builder.Services.AddControllersWithViews();

            WebApplication app = builder.Build();

            // Инициализация на Identity ролите ще бъде тук.
            // Initialization of Identity roles
            using (IServiceScope scope = app.Services.CreateScope())
            {
                RoleManager<IdentityRole> roleManager =
                    scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                await IdentitySeeder.SeedRolesAsync(roleManager);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }


            // Handling HTTP status codes without a custom page            
            app.UseStatusCodePagesWithReExecute("/Home/Error","?statusCode={0}");

            app.UseHttpsRedirection();
            app.UseStaticFiles();


            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");



           
            app.MapRazorPages();

            app.Run();
        }

        private static void ConfigureIdentityOptions(IdentityOptions options, ConfigurationManager configuration)
        {
            options.Password.RequireDigit = configuration.GetValue<bool>("Identity:Password:RequireDigit");
            options.Password.RequireLowercase = configuration.GetValue<bool>("Identity:Password:RequireLowercase");
            options.Password.RequireUppercase = configuration.GetValue<bool>("Identity:Password:RequireUppercase"); 
            options.Password.RequireNonAlphanumeric = configuration.GetValue<bool>("Identity:Password:RequireNonAlphanumeric"); 
            options.Password.RequiredUniqueChars = configuration.GetValue<int>("Identity:Password:RequiredUniqueChars");                  
            options.Password.RequiredLength = configuration.GetValue<int>("Identity:Password:RequiredLength"); 
            options.SignIn.RequireConfirmedAccount = configuration.GetValue<bool>("Identity:SignIn:RequireConfirmedAccount");
            options.User.RequireUniqueEmail = configuration.GetValue<bool>("Identity:User:RequireUniqueEmail");

        }
    }
}
