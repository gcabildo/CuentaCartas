using Microsoft.Maui.Animations;
using System.Threading.Tasks;
using static MauiApp2.Enumerables;

namespace MauiApp2
{
    public partial class App : Application
    {

        public static int _CantidadCartasPorPalo { get { return 13; } }
        public static int _CantidadPalosPorMazo { get { return 4; } }
        public static int CantidadMazos = 0;
        public static int CantidadTotalPorCarta { get => CantidadMazos * _CantidadPalosPorMazo;  }

        public static Dictionary<string, int> ArregloDeGuardado = new Dictionary<string, int>();
        public App()
        {
            InitializeComponent();

            CantidadMazos = Preferences.Get("_cantidadmazos_", 3);
            RecuperaEstado();
            
            
            MainPage = new AppShell();


        }

        private void GuardaEstado()
        {
            Preferences.Set("_cantidadmazos_", CantidadMazos);

            foreach (var itemArreglo in ArregloDeGuardado)
            {
                Preferences.Set(itemArreglo.Key, itemArreglo.Value);
            }
        }


        public void RecuperaEstado()
        {
            CantidadMazos = Preferences.Get("_cantidadmazos_", 3);

            ArregloDeGuardado = new Dictionary<string, int>();
            foreach (var itemEnum in Enum.GetValues(typeof(CodigoCarta)))
            {
                // Crear la llave para Preferences
                string llaveCarta = itemEnum.ToString() ?? "_Carta" + itemEnum;

                // Obtener el valor guardado
                int valorCartaGuardado = Preferences.Get(llaveCarta, CantidadTotalPorCarta);

                // Guardar en el diccionario
                ArregloDeGuardado.Add(llaveCarta, valorCartaGuardado);
            }
        }

        protected override void OnSleep()
        {
            GuardaEstado();
        }

        protected override void OnResume()
        {
            RecuperaEstado();
        }

        
    }
}
