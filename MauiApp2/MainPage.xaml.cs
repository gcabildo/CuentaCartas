
using Android.Telephony;
using MauiApp2.Controls;
using System.Linq;
using System.Runtime.Serialization;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        private static bool CartaSumaActivada { get; set; } = false;
        public MainPage()
        {
            InitializeComponent();

            AgregaTarjetasJuego();

            AgregaCartaDeSuma();

        }

        private void AgregaCartaDeSuma()
        {
            var cartaNueva = new CardView();
            string nombreCarta = "_CartaSumarCarta";

            cartaNueva.Numero = "";
            cartaNueva.EtiquetaContador = "+ 1";
            cartaNueva.LabelContador.TextColor = Colors.Green;
            cartaNueva.LabelContador.FontSize = 16;
            cartaNueva.LabelContador.FontFamily = "OpenSansBold";
            cartaNueva.GestureRecognizers.Clear();
            cartaNueva.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command((object sender) => 
                {
                    ClickTarjetaSuma(sender);
                }
                ),
                CommandParameter = cartaNueva
            });
            cartaNueva.StyleId = nombreCarta;

            cartaNueva.EventoDeConteo += async (delta) => { await MostrarFeedbackAsync(delta); };

            FlexLayoutContainer.Add(cartaNueva);
        }

        private void AgregaTarjetasJuego()
        {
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

        private void ClickTarjetaSuma(object sender)
        {

            if (MainPage.EstaCartaSumaActiva())
            {
                MainPage.DesactivaCartaSuma();
                DesactivaEstiloCartaSuma(sender);
            }
            else
            {
                MainPage.ActivaCartaSuma();
                ActivaEstiloCartaSuma(sender);

            }
        }

        private void ActivaEstiloCartaSuma(object sender)
        {
            var tarjeta = (CardView)sender;

            var borde = (Border)tarjeta.FindByName("BordoTarjeta");
            borde.Stroke = Colors.CadetBlue;
            borde.StrokeThickness = 5;

        }

        private void DesactivaEstiloCartaSuma(object sender)
        {
            var tarjeta = (CardView)sender;

            var borde = (Border)tarjeta.FindByName("BordoTarjeta");
            borde.Stroke = Colors.Black;
            borde.StrokeThickness = 2;
        }

        public static void DesactivaCartaSuma()
        {
            CartaSumaActivada = false;
        }

        public static void ActivaCartaSuma()
        {
            CartaSumaActivada = true;
        }

        public static bool EstaCartaSumaActiva()
        {
            return CartaSumaActivada;
        }

    }

}


