
namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        string? numeroTraducido;

        public MainPage()
        {
            InitializeComponent();
        }


        private async void SumaCarta(object sender, EventArgs e)
        {
            await((ImageButton)sender).ScaleTo(0.9, 80);
            await((ImageButton)sender).ScaleTo(1.0, 80);
            //var boton = (Button)sender;

            //var valorGuardado = (int)Preferences.Get(boton.StyleId, 0);
            //valorGuardado++;

            //Preferences.Set(boton.StyleId, valorGuardado);

            //boton.Text = valorGuardado.ToString();

        }

        private async void RestarCarta(object sender, EventArgs e)
        {
            await ((ImageButton)sender).ScaleTo(0.9, 80);
            await ((ImageButton)sender).ScaleTo(1.0, 80);
            //var boton = (Button)sender;

            //var valorGuardado = (int)Preferences.Get(boton.StyleId, 0);
            //valorGuardado++;

            //Preferences.Set(boton.StyleId, valorGuardado);

            //boton.Text = valorGuardado.ToString();

        }

        //private void BorraCartasContadas()
        //{
        //    Preferences.Clear();
        //    LimpiaConteoEnPantalla();

        //}

        //private void LimpiaConteoEnPantalla()
        //{
        //}


    }
        
}


