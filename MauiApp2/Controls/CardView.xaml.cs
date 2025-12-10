namespace MauiApp2.Controls;

public partial class CardView : ContentView
{
    private int contador = 0;
    public event Action<int>? EventoDeConteo;
    public event Action? EventoClickTarjeta;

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
        get => this.StyleId;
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


    private void ClickEnCarta(object sender, TappedEventArgs e)
    {
        contador = Convert.ToInt32(EtiquetaContador);
        App.ArregloDeGuardado[IdentificadorControl] = contador;

        int valorCarta = 0;

        valorCarta = (MainPage.EstaCartaSumaActiva()) ? 1 : -1;

        //Carta mayor a 0 y
        //Carta menor a la cantidad total permitida
        if ((contador + valorCarta) < 0 || (contador + valorCarta) > App.CantidadTotalPorCarta)
        {
            return;
        }

        contador += valorCarta;
        App.ArregloDeGuardado[IdentificadorControl] = contador;

        EtiquetaContador = contador.ToString();
        EtiquetaPorcentajeSalida = DamePorcentajeSalidaCarta(contador);

        Animacion(sender, e);
        VibrarTelefono();
        EventoDeConteo?.Invoke(valorCarta);
        EventoClickTarjeta?.Invoke();

    }

    private string DamePorcentajeSalidaCarta(int cantidadCarta)
    {
        decimal porcentaje = (cantidadCarta * 100) / App.CantidadTotalPorCarta;

        porcentaje = Math.Round(porcentaje, 1);

        return $"{porcentaje}%";
    }

    private async void Animacion(object sender, TappedEventArgs e){
        await ((ContentView)sender).ScaleTo(0.97, 80, Easing.CubicOut);
        await ((ContentView)sender).ScaleTo(1, 80, Easing.CubicIn);
    }

    private void VibrarTelefono(long Milisegundos = 100)
    {
        Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(Milisegundos));
    }

}
