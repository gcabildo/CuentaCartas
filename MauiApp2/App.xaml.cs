using System.Threading.Tasks;

namespace MauiApp2
{
    public partial class App : Application
    {

        public static Dictionary<string, int> ArregloDeGuardado = new Dictionary<string, int>();
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();

            
        }


        protected override void OnSleep()
        {
            
        }

        protected override void OnResume()
        {
            

        }
    }
}
