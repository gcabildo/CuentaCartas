namespace MauiApp2.Controls;

public partial class CardView : Frame
{
    private int contador = 0;
    public event Action<int>? EventoDeConteo;

    public static readonly BindableProperty NumeroProperty =
        BindableProperty.Create(nameof(Numero), typeof(string), typeof(CardView), "", propertyChanged: OnNumeroChanged);

    public string Numero
    {
        get => (string)GetValue(NumeroProperty);
        set => SetValue(NumeroProperty, value);
    }

    private string IdControl
    {
        get => this.Id.ToString();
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

    private async void SumarCarta(object sender, TappedEventArgs e)
    {
        contador = (int)Preferences.Get(IdControl, 0);
        if (contador < 9)
        {
            contador++;
            Preferences.Set(IdControl, contador);
            
            lblContador.Text = contador.ToString();
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(50));

            await((Frame)sender).ScaleTo(0.9, 50);
            await((Frame)sender).ScaleTo(1.0, 50);

            EventoDeConteo?.Invoke(1);
        }
    }

    private async void RestarCarta(object sender, TappedEventArgs e)
    {
        contador = (int)Preferences.Get(IdControl, 0);
        if(contador > 0)
        {
            contador--;
            Preferences.Set(IdControl, contador);

            lblContador.Text = contador.ToString();
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(200));

            await((Frame)sender).ScaleTo(0.9, 50);
            await((Frame)sender).ScaleTo(1.0, 50);

            EventoDeConteo?.Invoke(-1);
        }
    }

}
