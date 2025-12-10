
using MauiApp2.Controls;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        private static bool CartaSumaActivada { get; set; } = false;
        private List<CardView> listaCartas = new List<CardView>();
        public MainPage()
        {
            InitializeComponent();

            AgregaTarjetasJuego();

            AgregaCartaDeSuma();

            ActualizaConteoTotal();

        }

        private void AgregaCartaDeSuma()
        {
            var cartaNueva = new CardView();
            string nombreCarta = "_CartaSumarCarta";

            cartaNueva.Numero = "";
            cartaNueva.EtiquetaContador = "+ 1";
            cartaNueva.EtiquetaPorcentajeSalida = "";
            cartaNueva.StyleId = nombreCarta;
            cartaNueva.AutomationId = nombreCarta;
            cartaNueva.LabelContador.TextColor = Colors.Green;
            cartaNueva.LabelContador.FontSize = 16;
            cartaNueva.LabelContador.FontFamily = "OpenSansBold";
            cartaNueva.GestureRecognizers.Clear();
            cartaNueva.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() => 
                {
                    ClickTarjetaSuma();
                }
                )
            });
            cartaNueva.StyleId = nombreCarta;

            cartaNueva.EventoDeConteo += async (delta) => { await MostrarFeedbackAsync(delta); };

            Contenedor_FlexLayout.Add(cartaNueva);
        }

        private void AgregaTarjetasJuego()
        {
            foreach (var itemArreglo in App.ArregloDeGuardado)
            {
                var cartaNueva = new CardView();
                string nombreCarta = itemArreglo.Key.Replace("_Carta", "");

                cartaNueva.Numero = nombreCarta;
                cartaNueva.EtiquetaContador = itemArreglo.Value.ToString();
                cartaNueva.EtiquetaPorcentajeSalida = DamePorcentajeSalidaCartaDelegado(App._CantidadTotalPorCarta);
                cartaNueva.StyleId = itemArreglo.Key; // Asignar el identificador de la carta
                cartaNueva.AutomationId = itemArreglo.Key;

                //AsignoEvento de animación a cada carta
                cartaNueva.EventoDeConteo += async (delta) => { await MostrarFeedbackAsync(delta); };

                //AsignoEvento de animación a cada carta
                cartaNueva.EventoClickTarjeta_Delegado +=  () => { 
                    DesactivaCartaSumaDelegado();
                    ConteoTotalDelegado();
                    RepintaPorcentajeEnTarjetasDelegado();
                };
                
                listaCartas.Add(cartaNueva);
                Contenedor_FlexLayout.Add(cartaNueva);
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

        private void ClickTarjetaSuma()
        {
            var tarjetaSuma = (CardView)Contenedor_FlexLayout.Children.FirstOrDefault(c => c.AutomationId == "_CartaSumarCarta")!;

            if (tarjetaSuma == null)
            {
                return;
            }

            if (MainPage.EstaCartaSumaActiva())
            {
                MainPage.DesactivaCartaSuma(tarjetaSuma);
                return;
            }
            MainPage.ActivaCartaSuma(tarjetaSuma);
        }

        public void DesactivaCartaSumaDelegado()
        {
            var tarjetaSuma = (CardView)Contenedor_FlexLayout.Children.FirstOrDefault(c => c.AutomationId == "_CartaSumarCarta")!;

            if (tarjetaSuma == null)
            {
                return;
            }

            DesactivaCartaSuma(tarjetaSuma);
        }

        private void ActualizaConteoTotal()
        {
            ConteoTotalDelegado();
        }
        private void ConteoTotalDelegado()
        {
            int sumaCartasContadas = App.ArregloDeGuardado.Sum(c => c.Value);
            var totalCartas = App._CantidadCartasPorPalo * App._CantidadTotalPorCarta;

            string texto = $"{sumaCartasContadas}/{totalCartas}";
            lblTituloCentral.Text = texto;
        }
        private static void DesactivaCartaSuma(object sender)
        {
            CartaSumaActivada = false;
            var tarjeta = (CardView)sender;


            var borde = (Border)tarjeta.FindByName("BordoTarjeta");
            borde.BackgroundColor = Colors.White;
            borde.Stroke = Colors.Black;
            borde.StrokeThickness = 2;
        }

        public static void ActivaCartaSuma(object sender)
        {
            CartaSumaActivada = true;
            var tarjeta = (CardView)sender;


            var borde = (Border)tarjeta.FindByName("BordoTarjeta");
            borde.BackgroundColor = Colors.Gray;
            borde.Stroke = Colors.LightBlue;
            borde.StrokeThickness = 5;

        }

        public static bool EstaCartaSumaActiva()
        {
            return CartaSumaActivada;
        }

        private void RepintaConteoEnTarjetas()
        {
            foreach (var itemArreglo in App.ArregloDeGuardado)
            {
                var tarjeta = listaCartas.FirstOrDefault(c => c.AutomationId == itemArreglo.Key)!;

                if(tarjeta == null)
                {
                    continue;
                }

                tarjeta.EtiquetaContador = itemArreglo.Value.ToString();
                tarjeta.EtiquetaPorcentajeSalida = DamePorcentajeSalidaCartaDelegado(itemArreglo.Value);
            }
        }

        private void RepintaPorcentajeEnTarjetasDelegado()
        {
            foreach (var itemArreglo in App.ArregloDeGuardado)
            {
                var tarjeta = listaCartas.FirstOrDefault(c => c.AutomationId == itemArreglo.Key)!;

                if (tarjeta == null)
                {
                    continue;
                }

                tarjeta.EtiquetaContador = itemArreglo.Value.ToString();
                tarjeta.EtiquetaPorcentajeSalida = DamePorcentajeSalidaCartaDelegado(itemArreglo.Value);
                
            }
        }

        private string DamePorcentajeSalidaCartaDelegado(int cantidadCarta)
        {
            int cantidadCartasActuales = App.ArregloDeGuardado.Sum(c => c.Value);
            decimal porcentaje = 100 * ((decimal)cantidadCarta / (decimal)cantidadCartasActuales);

            porcentaje = Math.Round(porcentaje,2);

            return $"{porcentaje}%";
        }

        private void ReiniciarPreferenciasDeCartas()
        {
            App.ArregloDeGuardado = new Dictionary<string, int>();
            foreach (var itemEnum in Enum.GetValues(typeof(CodigoCarta)))
            {
                // Crear la llave para Preferences
                string llaveCarta = itemEnum.ToString() ?? "_Carta" + itemEnum;

                // Guardar el valor en preferencias
                Preferences.Set(llaveCarta, App._CantidadTotalPorCarta);

                // Guardar en el diccionario
                App.ArregloDeGuardado.Add(llaveCarta, App._CantidadTotalPorCarta);
            }
        }

        private void AccionReinicarCuenta(object sender, EventArgs e)
        {
            AccionReinicarCuenta();
        }
        private void AccionReinicarCuenta()
        {
            ReiniciarPreferenciasDeCartas();
            RepintaConteoEnTarjetas();
            ConteoTotalDelegado();
            VibrarTelefono(200);
        }

        private void VibrarTelefono(long Milisegundos = 100)
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(Milisegundos));
        }

        private void AccionAbrirAjustes(object sender, EventArgs e)
        {
            ModalPanel.IsVisible = !ModalPanel.IsVisible;
            lblCantidadMazos_Modal.Text = App._CantidadMazos.ToString();
        }

        private void CerrarModal_Clicked(object sender, EventArgs e)
        {
            ModalPanel.IsVisible = false;
        }

        private void AceptarCantidadMazos(object sender, EventArgs e)
        {
            App._CantidadMazos = Convert.ToInt32(lblCantidadMazos_Modal.Text);
            AccionReinicarCuenta();
            ModalPanel.IsVisible = false;
        }

        private void DecrementaMazo(object sender, EventArgs e)
        {
            int cantidadActual = Convert.ToInt32(lblCantidadMazos_Modal.Text);
            if (cantidadActual <= 1)
                return;

            lblCantidadMazos_Modal.Text = (--cantidadActual).ToString();
        }

        private void IncrementaMazo(object sender, EventArgs e)
        {
            int cantidadActual = Convert.ToInt32(lblCantidadMazos_Modal.Text);
            if (cantidadActual >= 8)
                return;

            lblCantidadMazos_Modal.Text = (++cantidadActual).ToString();
        }
    }

}


