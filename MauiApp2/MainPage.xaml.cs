
using Android.Telephony;
using MauiApp2.Controls;
using System.Linq;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();


            foreach (var itemArreglo in App.ArregloDeGuardado)
            {
                var cartaNueva = new CardView();
                string nombreCarta = itemArreglo.Key.Replace("_Carta", "");

                cartaNueva.Numero = nombreCarta;
                cartaNueva.EtiquetaContador = itemArreglo.Value.ToString();
                cartaNueva.StyleId = itemArreglo.Key; // Asignar el identificador de la carta

                //AsignoEvento de animación a cada carta
                cartaNueva.EventoDeConteo += async (delta) => { await MostrarFeedbackAsync(delta); };

                FlexLayoutContainer.Add(cartaNueva);
            }

        }

        private async Task MostrarFeedbackAsync(int conteo)
        {
            string anuncio = "";
            Color? colorTexto = Colors.Gray;
            if (conteo > 0)
            {
                anuncio = "+ 1";
                colorTexto = Colors.Green;
            }
            else
            {
                anuncio = "- 1";
                colorTexto = Colors.Red;
            }
            
            lblFeedback.Text = anuncio;

            // Estado inicial
            lblFeedback.Opacity = 0;
            lblFeedback.TranslationY = 20;
            lblFeedback.TextColor = colorTexto;


            // Animación de entrada
            await Task.WhenAll(
                lblFeedback.FadeTo(1, 150),     // aparece
                lblFeedback.TranslateTo(0, -20, 150) // sube
            );

            // Pequeña pausa visible
            await Task.Delay(200);

            // Animación de salida
            await Task.WhenAll(
                lblFeedback.FadeTo(0, 250),
                lblFeedback.TranslateTo(0, -40, 250)
            );
        }

        private async void pruebaClic(object sender, TappedEventArgs e)
        {
            await((ContentView)sender).ScaleTo(0.97, 80, Easing.CubicOut);
            await((ContentView)sender).ScaleTo(1, 80, Easing.CubicIn);
        }
    }

}


