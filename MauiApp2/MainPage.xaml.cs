
using Android.Telephony;
using MauiApp2.Controls;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            foreach (var child in FlexLayoutContainer.Children)
            {
                if (child is CardView card)
                {
                    card.EventoDeConteo += async (delta) =>{ await MostrarFeedbackAsync(delta); };
                }
            }

        }


        public void RecuperaEstado()
        {

            foreach (var itemGuardado in App.ArregloDeGuardado)
            {

            }

            foreach (var child in FlexLayoutContainer.Children)
            {
                if (child is CardView card)
                {
                    card.EventoDeConteo += async (delta) =>
                    {
                        await MostrarFeedbackAsync(delta);
                    };

                    string nombre = card.StyleId;
                    int valorGuardado = (int)Preferences.Get(nombre, 0);
                    
                    var lblNumero = (Label)card.FindByName("lblContador");
                    lblNumero.Text = valorGuardado.ToString();
                }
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



    }

}


