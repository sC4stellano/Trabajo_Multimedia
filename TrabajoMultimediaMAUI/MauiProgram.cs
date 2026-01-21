using Microsoft.Extensions.Logging;
using TrabajoMultimediaMAUI.Services;

namespace TrabajoMultimediaMAUI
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<HttpClient>(s => {
                var client = new HttpClient();
                client.BaseAddress = new Uri("https://localhost:7013"); // Cambia por tu API
                return client;
            });
            builder.Services.AddTransient<IRestService, RestService>();
            builder.Services.AddSingleton<DatabaseService>(); // Para SQLite local

            // Páginas y navegación
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<PeliculasPage>();
            builder.Services.AddTransient<BuscarPeliculasPage>();
            builder.Services.AddSingleton<MainPage>();








            return builder.Build();
        }
    }
}
