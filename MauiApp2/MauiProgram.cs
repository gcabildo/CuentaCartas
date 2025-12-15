using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace MauiApp2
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

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<IServicioDeTeclado, TecladoServicio>();

            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(MainPage), (handler, view) =>
            {

            
                    var tecladoServicio =
                        handler.MauiContext.Services.GetService<IServicioDeTeclado>();
#if WINDOWS

                        var nativeWindow = handler.PlatformView;     
                        nativeWindow.Content.KeyUp += (_, e) =>{
                            tecladoServicio?.ProcesaTeclaPresionada(e.Key);
                        };

#endif
            });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

    }
}
