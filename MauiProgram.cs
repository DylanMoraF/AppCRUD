using AppCRUD.Services;
using Microsoft.Extensions.Logging;

namespace AppCRUD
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

            // 1. Forzar la inicialización del motor nativo SQLite en Android/iOS
            SQLitePCL.Batteries_V2.Init();

            // 2. Registrar el servicio de base de datos
            builder.Services.AddSingleton<DatabaseService>();

            // 3. Registrar la página principal (¡Esencial fuera de #if DEBUG para que funcione siempre!)
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}