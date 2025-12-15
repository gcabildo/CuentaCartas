using Microsoft.Maui.Controls.PlatformConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2
{
    public class TecladoServicio : IServicioDeTeclado
    {
#if WINDOWS
        public event Action<Windows.System.VirtualKey>? EventoTeclaPresionada;


        public void ProcesaTeclaPresionada(Windows.System.VirtualKey tecla)
        {
            EventoTeclaPresionada?.Invoke(tecla);
        }
#endif
    }
}
