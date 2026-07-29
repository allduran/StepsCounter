using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using Plugin.Maui.Health;
using StepsCounter.Services;
using StepsCounter.ViewModels;

namespace StepsCounter
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Proveedor del paquete de salud que conecta con Health Connect o HealthKit.
            builder.Services.AddSingleton(HealthDataProvider.Default);
            // Servicio sin estado para convertir pasos en distancia estimada.
            builder.Services.AddSingleton<DistanceCalculator>();
            // Expone el acceso a datos de salud mediante una interfaz testeable.
            builder.Services.AddSingleton<IHealthService, HealthService>();
            // La página y su modelo se crean para cada navegación.
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<MainPage>();
            // La aplicación recibe el contenedor de servicios para resolver la página inicial.
            builder.Services.AddSingleton<App>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
