using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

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

            // Register DatabaseService (real on Windows, stub elsewhere)
            builder.Services.AddSingleton<Services.DatabaseService>();

            return builder.Build();
        }
    }
}
