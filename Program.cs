using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using UsedCarsApp.Data;
using UsedCarsApp.Models;
using UsedCarsApp;
using System.Globalization;

public partial class Program
{
    public static IConfiguration Configuration;
    public static async Task Main(string[] args)   // bitno: async Task Main
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton<IStringLocalizerFactory, ResourceManagerStringLocalizerFactory>();
        builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");


        builder.Services.AddLocalization(opts => { opts.ResourcesPath = "Resources"; });


        // Add services to the container.
        builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(UsedCarsApp.SharedResource));
    });


        builder.Services.AddDbContext<UsedCarsAppContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PrimaryConnectionString")));

        builder.Services.AddDbContext<VozilaContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PrimaryConnectionString")));

        builder.Services.AddIdentity<CustomUser, IdentityRole>(options =>
            options.SignIn.RequireConfirmedAccount = true)
            .AddEntityFrameworkStores<UsedCarsAppContext>()
            .AddDefaultUI()
            .AddDefaultTokenProviders();

       
        var app = builder.Build();

        Configuration = app.Configuration;

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        var supportedCultures = new[] { "en", "de-DE", "sr-Latn-RS" };

        var localizationOptions = new RequestLocalizationOptions()
            .SetDefaultCulture(supportedCultures[0])
            .AddSupportedCultures(supportedCultures)
            .AddSupportedUICultures(supportedCultures);

        localizationOptions.RequestCultureProviders = new IRequestCultureProvider[]
        {
             new CookieRequestCultureProvider(),
             new QueryStringRequestCultureProvider(),
              new AcceptLanguageHeaderRequestCultureProvider()
        };

        app.UseRequestLocalization(localizationOptions);
        app.UseAuthentication();
        app.UseAuthorization();



        app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.MapRazorPages();

        // Ovde pozivamo helper metodu za seedovanje
        await CreateRolesAndAdminUserAsync(app);

        app.Run();
    }

    // Helper metoda — unutar klase Program, ispod Main
    private static async Task CreateRolesAndAdminUserAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<CustomUser>>();

        // Kreiraj Admin rolu ako ne postoji
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Kreiraj admin korisnika ako ne postoji
        string adminEmail = "admin@UsedCarsApp.com";
        string adminPassword = "Admin123!"; // promeni u jaku lozinku

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new CustomUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                PreferredLanguage = "en"
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
