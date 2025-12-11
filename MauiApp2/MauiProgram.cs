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


            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(MainPage), (handler, view) =>
            {
#if WINDOWS
                var nativeWindow = handler.PlatformView;     
                nativeWindow.Content.KeyUp += MAUI_Windows_PreviewKeyUp;

#endif
            });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

#if WINDOWS
           

            private static void MAUI_Windows_PreviewKeyUp(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)    
            {
                    
                    var tecla = e.Key;
                    System.Diagnostics.Debug.WriteLine($"Tecla presionada: {tecla}");
                    if (Application.Current?.MainPage is MainPage mainPage)
                    {
                        mainPage.ProcesaTecla(tecla);

                    }
             }
#endif


    }
}
