using static MauiApp2.Enumerables;

namespace MauiApp2.Controls;

public partial class CardView : ContentView
{
    private int contador = 0;
    public event Action<int>? EventoDeConteo;
    public event Action? EventoClickTarjeta_Delegado;
    public event Action<CodigoCarta>? EventoClickConteoClasico_Delegado;

    public static readonly BindableProperty NumeroProperty =
        BindableProperty.Create(nameof(Numero), typeof(string), typeof(CardView), "", propertyChanged: OnNumeroChanged);

    public string EtiquetaContador
    {
        get => lblContador.Text;
        set => lblContador.Text = value;
    }

    public string EtiquetaPorcentajeSalida
    {
        get => lblPorcetajeSalida.Text;
        set => lblPorcetajeSalida.Text = value;
    }

    public Label LabelPorcentajeSalida
    {
        get => lblPorcetajeSalida;
        set => lblPorcetajeSalida = value;
    }

    public Label LabelContador
    {
        get => lblContador;
        set => lblContador = value;
    }

    public string Numero
    {
        get => (string)GetValue(NumeroProperty);
        set => SetValue(NumeroProperty, value);
    }

    private string IdentificadorControl
    {
        get => this.AutomationId;
    }

    private static void OnNumeroChanged(BindableObject bindable, object oldVal, object newVal)
    {
        var control = (CardView)bindable;
        control.lblNumero.Text = newVal.ToString();
    }

    public CardView()
    {
        InitializeComponent();
    }

    public void ClickEnCartaExt(CardView cardView)
    {
        ClickEnCarta(this, null);
    }


    private void ClickEnCarta(object sender, TappedEventArgs e)
    {
        contador = Convert.ToInt32(EtiquetaContador);
        App.ArregloDeGuardado[IdentificadorControl] = contador;

        int valorCarta = 0;

        valorCarta = (MainPage.EstaCartaSumaActiva()) ? 1 : -1;

        //Carta mayor a 0 y
        //Carta menor a la cantidad total permitida
        if ((contador + valorCarta) < 0 || (contador + valorCarta) > App._CantidadTotalPorCarta)
        {
            return;
        }

        contador += valorCarta;
        App.ArregloDeGuardado[IdentificadorControl] = contador;

        CodigoCarta codigoCarta = (CodigoCarta)Enum.Parse(typeof(CodigoCarta),IdentificadorControl);

        EtiquetaContador = contador.ToString();


        AnimacionCardView(sender); 
        VibrarTelefono();
        EventoDeConteo?.Invoke(valorCarta);
        EventoClickTarjeta_Delegado?.Invoke();
        EventoClickConteoClasico_Delegado?.Invoke(codigoCarta);

    }

    private async void AnimacionCardView(object sender){
        var tarjeta = (ContentView)sender;
        var borde = (Border)tarjeta.FindByName("BordoTarjeta");
        borde.BackgroundColor = Colors.Gray;
        borde.Stroke = Colors.LightBlue;
        borde.StrokeThickness = 5;

        await ((ContentView)sender).ScaleTo(0.97, 80, Easing.CubicOut);
        await ((ContentView)sender).ScaleTo(1, 80, Easing.CubicIn);


        borde.BackgroundColor = Colors.White;
        borde.Stroke = Colors.Black;
        borde.StrokeThickness = 1;

    }

    private void VibrarTelefono(long Milisegundos = 100)
    {
        if(OperatingSystem.IsAndroid())
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(Milisegundos));
        }
    }

}
