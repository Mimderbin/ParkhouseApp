using Microsoft.Extensions.Logging;
using ParkhouseApp.Services;
using ParkhouseApp.ViewModels;
using ParkhouseApp.Views;


namespace ParkhouseApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IParkingService, ParkingService>();

            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<SessionViewModel>();
            builder.Services.AddSingleton<HistoryViewModel>();

            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<SessionPage>();
            builder.Services.AddSingleton<HistoryPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
