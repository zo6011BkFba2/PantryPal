using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PantryPal.Services;
using PantryPal.Services.Abstractions;

namespace PantryPal
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            // Load appsettings.json from packaged assets (cross‑platform)
            using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json")
                                         .GetAwaiter().GetResult();
            builder.Configuration.AddJsonStream(stream);

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Register services using abstractions
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<IPantryService, PantryService>();
            builder.Services.AddSingleton<IShoppingService, ShoppingService>();
            builder.Services.AddSingleton<ISettingsService, SettingsService>();
            builder.Services.AddSingleton<IRecipeService, RecipeService>(); // recipes
            builder.Services.AddSingleton<INotificationService, NotificationService>(); // NEW: in-app notifications
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IRoleService, RoleService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();

            return builder.Build();
        }
    }
}
