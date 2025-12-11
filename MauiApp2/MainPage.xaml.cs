
using AndroidX.AppCompat.Widget;
using MauiApp2.Controls;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        private static bool CartaSumaActivada { get; set; } = false;
        private List<CardView> listaCartas = new List<CardView>();
        private List<CardView> listaCartaBaja = new List<CardView>();
        private List<CardView> listaCartaAlta = new List<CardView>();
        private Label EtiquetaGrupoBajas;
        private Label EtiquetaGrupoAltas;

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
            var verticalLayBajas = new VerticalStackLayout()
            {
                BackgroundColor = Colors.Gray,
                HeightRequest = 80,
                AutomationId = "_VerticalLayBajas"
            };

            var verticalLayAltas = new VerticalStackLayout()
            {
                BackgroundColor = Colors.Green,
                HeightRequest = 80,
                AutomationId = "_VerticalLayAltas"
            };

            EtiquetaGrupoBajas = new Label() { 
                Text = ""
                ,AutomationId ="lblGrupoBajas"
                ,TextColor = Colors.White
                ,FontSize = 11
                ,HorizontalTextAlignment = TextAlignment.Center
                ,Margin = -7
            };

            EtiquetaGrupoAltas = new Label()
            {
                Text = ""
               ,AutomationId = "lblGrupoAltas"
               ,TextColor = Colors.White
               ,FontSize = 11
               ,HorizontalTextAlignment = TextAlignment.Center
               ,Margin = -7
            };

            var flexLayBajas = new FlexLayout(){};
            var flexLayAltas = new FlexLayout(){ };

            
            verticalLayBajas.Add(flexLayBajas);
            verticalLayAltas.Add(flexLayAltas);
            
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

                Enum.TryParse<CodigoCarta>(itemArreglo.Key, out CodigoCarta enumCodigoCarta);
                int valorCodigoCarta = (int)enumCodigoCarta;

                //Agrego a Grupo de cartas bajas
                if(valorCodigoCarta >= 2 && valorCodigoCarta <= 5)
                {
                    if (!Contenedor_FlexLayout.Children.Any(c => c.AutomationId == verticalLayBajas.AutomationId))
                        Contenedor_FlexLayout.Add(verticalLayBajas);

                    flexLayBajas.Add(cartaNueva);
                    listaCartaBaja.Add(cartaNueva);
                }
                //Agrego a Grupo de cartas Altas
                else if (valorCodigoCarta >= 10 && valorCodigoCarta <= 13)
                {
                    if (!Contenedor_FlexLayout.Children.Any(c => c.AutomationId == verticalLayAltas.AutomationId))
                        Contenedor_FlexLayout.Add(verticalLayAltas);

                    flexLayAltas.Add(cartaNueva);
                    listaCartaAlta.Add(cartaNueva);
                }// Agrego al resto de cartas
                else
                {
                    Contenedor_FlexLayout.Add(cartaNueva);
                }

            }

            verticalLayBajas.Add(EtiquetaGrupoBajas);
            verticalLayAltas.Add(EtiquetaGrupoAltas);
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

            RepitaPorcentajeEnGrupo();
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

        private void RepitaPorcentajeEnGrupo()
        {
            EtiquetaGrupoBajas.Text = DamePorcentajeSalidaGrupo(GrupoCarta.CartaBaja);
            EtiquetaGrupoAltas.Text = DamePorcentajeSalidaGrupo(GrupoCarta.CartaAlta);
        }

        private string DamePorcentajeSalidaCartaDelegado(int cantidadCarta)
        {
            int cantidadCartasActuales = App.ArregloDeGuardado.Sum(c => c.Value);
            decimal porcentaje = 100 * ((decimal)cantidadCarta / (decimal)cantidadCartasActuales);

            porcentaje = Math.Round(porcentaje,2);

            return $"{porcentaje}%";
        }

        private string DamePorcentajeSalidaGrupo(GrupoCarta grupoCarta)
        {
            string respuesta = "";
            if (grupoCarta == GrupoCarta.CartaBaja)
            {
                decimal ValorSumado = listaCartaBaja.Sum(c => Convert.ToDecimal(c.EtiquetaPorcentajeSalida.Replace("%","")));

                respuesta = $"{ValorSumado}%";
            }
            else if (grupoCarta == GrupoCarta.CartaAlta)
            {
                decimal ValorSumado = listaCartaAlta.Sum(c => Convert.ToDecimal(c.EtiquetaPorcentajeSalida.Replace("%", "")));
                respuesta =  $"{ValorSumado}%";
            }
            return respuesta;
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


