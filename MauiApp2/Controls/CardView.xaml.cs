namespace MauiApp2.Controls;

public partial class CardView : ContentView
{
    private int contador = 0;
    public event Action<int>? EventoDeConteo;

    public static readonly BindableProperty NumeroProperty =
        BindableProperty.Create(nameof(Numero), typeof(string), typeof(CardView), "", propertyChanged: OnNumeroChanged);

    public string EtiquetaContador
    {
        get => lblContador.Text;
        set => lblContador.Text = value;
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

    private void SumarCarta(object sender, TappedEventArgs e)
    {
        Animacion(sender, e);


        //contador = Convert.ToInt32(EtiquetaContador);
        //App.ArregloDeGuardado[IdentificadorControl] = contador;
        //if (contador <= App.CantidadTotalPorCarta)
        //{
        //    contador++;
        //    App.ArregloDeGuardado[IdentificadorControl] = contador;

        //    EtiquetaContador = contador.ToString();

        //    //Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));

        //    //Animacion(sender, e);

        //    //EventoDeConteo?.Invoke(1);
        //}
    }

    private void RestarCarta(object sender, TappedEventArgs e)
    {
            Animacion(sender, e);

        //contador = Convert.ToInt32(EtiquetaContador);
        //App.ArregloDeGuardado[IdentificadorControl] = contador;
        //if (contador > 0)
        //{
        //    contador--;
        //    App.ArregloDeGuardado[IdentificadorControl] = contador;

        //    EtiquetaContador = contador.ToString();
            
        //    //Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(50));


        //    //EventoDeConteo?.Invoke(-1);
        //}
    }

    private async void Animacion(object sender, TappedEventArgs e){
        await ((ContentView)sender).ScaleTo(0.97, 80, Easing.CubicOut);
        await ((ContentView)sender).ScaleTo(1, 80, Easing.CubicIn);
    }

}
