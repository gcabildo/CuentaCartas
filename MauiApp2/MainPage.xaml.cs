
using MauiApp2.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        private static bool CartaSumaActivada { get; set; } = false;
        public static int ConteoClasico { get; set; } = 0;
        private List<CardView> listaCartas = new List<CardView>();
        private List<CardView> listaCartaBaja = new List<CardView>();
        private List<CardView> listaCartaAlta = new List<CardView>();
        private Label EtiquetaGrupoBajas = null!;
        private Label EtiquetaGrupoAltas = null!;
        private VerticalStackLayout layOutAltas = null!;
        private VerticalStackLayout layOutBajas = null!;

        private IServicioDeTeclado _tecladoServicio;
        public MainPage(IServicioDeTeclado servicioTeclado)
        {
            InitializeComponent();

            AgregaTarjetasJuego();

            AgregaCartaDeSuma();

            ActualizaConteoTotal();

#if WINDOWS
            _tecladoServicio = servicioTeclado;
            _tecladoServicio.EventoTeclaPresionada += ProcesaTecla;
#endif
        }


#if WINDOWS
        public void ProcesaTecla(Windows.System.VirtualKey tecla)
        {
            switch (tecla)
            {
                case Windows.System.VirtualKey.Add:
                    ClickTarjetaSuma();
                    break;
                case Windows.System.VirtualKey.Number1:
                case Windows.System.VirtualKey.NumberPad1:
                    ClickEnCarta(CodigoCarta._CartaA);
                    break;
                case Windows.System.VirtualKey.Number2:
                case Windows.System.VirtualKey.NumberPad2:
                    ClickEnCarta(CodigoCarta._Carta2);
                    break;
                case Windows.System.VirtualKey.Number3:
                case Windows.System.VirtualKey.NumberPad3:
                    ClickEnCarta(CodigoCarta._Carta3);
                    break;
                case Windows.System.VirtualKey.Number4:
                case Windows.System.VirtualKey.NumberPad4:
                    ClickEnCarta(CodigoCarta._Carta4);
                    break;
                case Windows.System.VirtualKey.Number5:
                case Windows.System.VirtualKey.NumberPad5:
                    ClickEnCarta(CodigoCarta._Carta5);
                    break;
                case Windows.System.VirtualKey.Number6:
                case Windows.System.VirtualKey.NumberPad6:
                    ClickEnCarta(CodigoCarta._Carta6);
                    break;
                case Windows.System.VirtualKey.Number7:
                case Windows.System.VirtualKey.NumberPad7:
                    ClickEnCarta(CodigoCarta._Carta7);
                    break;
                case Windows.System.VirtualKey.Number8:
                case Windows.System.VirtualKey.NumberPad8:
                    ClickEnCarta(CodigoCarta._Carta8);
                    break;
                case Windows.System.VirtualKey.Number9:
                case Windows.System.VirtualKey.NumberPad9:
                    ClickEnCarta(CodigoCarta._Carta9);
                    break;
                case Windows.System.VirtualKey.Number0:
                case Windows.System.VirtualKey.NumberPad0:
                    ClickEnCarta(CodigoCarta._Carta10);
                    break;
                case Windows.System.VirtualKey.Divide:
                case Windows.System.VirtualKey.J:
                    ClickEnCarta(CodigoCarta._CartaJ);
                    break;
                case Windows.System.VirtualKey.Multiply:
                case Windows.System.VirtualKey.Q:
                    ClickEnCarta(CodigoCarta._CartaQ);
                    break;
                case Windows.System.VirtualKey.Subtract:
                case Windows.System.VirtualKey.K:
                    ClickEnCarta(CodigoCarta._CartaK);
                    break;
                default:
                    break;
            }

        }
#endif

        private void ClickEnCarta(CodigoCarta codigoCarta)
        {
            var cardView = listaCartas.FirstOrDefault(c => c.AutomationId == codigoCarta.ToString());

            if(cardView != null)
            {
                cardView.ClickEnCartaExt(cardView);
            }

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
            layOutBajas = new VerticalStackLayout()
            {
                BackgroundColor = Colors.Gray,
                HeightRequest = 80,
                AutomationId = "_VerticalLayBajas"
            };

            layOutAltas = new VerticalStackLayout()
            {
                BackgroundColor = Colors.Gray,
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


            layOutBajas.Add(flexLayBajas);
            layOutAltas.Add(flexLayAltas);
            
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

                cartaNueva.EventoClickConteoClasico_Delegado += (codigoCarga) => {
                    ProcesaConteoClasico_delegado(codigoCarga);
                };

                listaCartas.Add(cartaNueva);

                Enum.TryParse<CodigoCarta>(itemArreglo.Key, out CodigoCarta enumCodigoCarta);
                int valorCodigoCarta = (int)enumCodigoCarta;

                //Agrego a Grupo de cartas bajas
                if(valorCodigoCarta >= (int)GrupoCartaBaja.Inicio && valorCodigoCarta <= (int)GrupoCartaBaja.Fin)
                {
                    if (!Contenedor_FlexLayout.Children.Any(c => c.AutomationId == layOutBajas.AutomationId))
                        Contenedor_FlexLayout.Add(layOutBajas);

                    flexLayBajas.Add(cartaNueva);
                    listaCartaBaja.Add(cartaNueva);
                }
                //Agrego a Grupo de cartas Altas
                else if (valorCodigoCarta >= (int)GrupoCartaAlta.Inicio && valorCodigoCarta <= (int)GrupoCartaAlta.Fin)
                {
                    if (!Contenedor_FlexLayout.Children.Any(c => c.AutomationId == layOutAltas.AutomationId))
                        Contenedor_FlexLayout.Add(layOutAltas);

                    flexLayAltas.Add(cartaNueva);
                    listaCartaAlta.Add(cartaNueva);
                }// Agrego al resto de cartas
                else
                {
                    Contenedor_FlexLayout.Add(cartaNueva);
                }

            }

            layOutBajas.Add(EtiquetaGrupoBajas);
            layOutAltas.Add(EtiquetaGrupoAltas);
        }

        private async Task MostrarFeedbackAsync(int conteo)
        {
            string anuncio = "";
            Color? colorTexto = Colors.Gray;
            if (conteo > 0)
            {
                anuncio = "+ 1";
                colorTexto = Colors.Lime;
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
            decimal ValorSumadoBajas = listaCartaBaja.Sum(c => Convert.ToDecimal(c.EtiquetaPorcentajeSalida.Replace("%", "")));
            decimal ValorSumadoAltas = listaCartaAlta.Sum(c => Convert.ToDecimal(c.EtiquetaPorcentajeSalida.Replace("%", "")));

            EtiquetaGrupoBajas.Text = $"{ValorSumadoBajas}%";
            EtiquetaGrupoAltas.Text = $"{ValorSumadoAltas}%";

            if(ValorSumadoAltas > ValorSumadoBajas)
            {
                layOutAltas.BackgroundColor = Colors.Green;
                layOutBajas.BackgroundColor = Colors.Gray;
            }
            else if(ValorSumadoAltas < ValorSumadoBajas)
            {
                layOutBajas.BackgroundColor = Colors.Green;
                layOutAltas.BackgroundColor = Colors.Gray;
            }
            else
            {
                layOutBajas.BackgroundColor = Colors.Gray;
                layOutAltas.BackgroundColor = Colors.Gray;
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
            ReiniciaHistorialCartas();
            RepintaConteoEnTarjetas();
            ConteoTotalDelegado();
            ReiniciaConteoClasico();
            RepintaConteoClasico();
            VibrarTelefono(200);
        }

        private void VibrarTelefono(long Milisegundos = 100)
        {
            if (OperatingSystem.IsAndroid())
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(Milisegundos));
            }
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

        public void ProcesaConteoClasico_delegado(CodigoCarta codigoCarta)
        {
            int valorCarta = (int)codigoCarta;

            if(valorCarta >= (int)GrupoCartaBaja.Inicio && valorCarta <= (int)GrupoCartaBaja.Fin)
            {
                // Carta Baja
                ConteoClasico += 1;
            }
            else if (valorCarta >= (int)GrupoCartaAlta.Inicio && valorCarta <= (int)GrupoCartaAlta.Fin)
            {
                // Carta Alta
                ConteoClasico -= 1;
            }

            RepintaConteoClasico();
            RepintaHistorialCartas(codigoCarta);
        }

        private void RepintaConteoClasico()
        {
            if(ConteoClasico > 0)
            {
                lblConteoClasico.TextColor = Colors.LightGreen;
            }
            else if(ConteoClasico < 0)
            {
                lblConteoClasico.TextColor = Colors.OrangeRed;
            }
            else
            {
                lblConteoClasico.TextColor = Colors.White;
            }

            lblConteoClasico.Text = ConteoClasico.ToString();
        }

        private void RepintaHistorialCartas(CodigoCarta codigoCarta)
        {
            string nombreCarta = codigoCarta.ToString().Replace("_Carta", "");
            string historial = lblHistorial.Text;

            string separardor = (historial == "") ? "" : ", ";

            historial = $"{nombreCarta}{separardor} {historial}";
            if (historial.Split(',').Length > 20)
            {
                historial = string.Join(", ", historial.Split(", ").SkipLast(1));
            }

            lblHistorial.Text = historial;
        }
        private void ReiniciaHistorialCartas()
        {
            lblHistorial.Text = "";
        }

        private void ReiniciaConteoClasico()
        {
            ConteoClasico = 0;
        }

#if WINDOWS

        public void ProcesaTeclaPresionada(Windows.System.VirtualKey tecla)
        {
            this.ProcesaTecla(tecla);
        }
#endif
    }

}


