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
            using (var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").Result)
            {
                builder.Configuration.AddJsonStream(stream);
            }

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

// DatabaseService uses Microsoft.Data.SqlClient, which is not supported on Android/iOS.
#if WINDOWS
            builder.Services.AddSingleton<Services.DatabaseService>();
#endif

            return builder.Build();
        }
    }
}
