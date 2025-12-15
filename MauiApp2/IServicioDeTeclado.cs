using Microsoft.Maui.Controls.PlatformConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2
{
    public interface IServicioDeTeclado
    {
#if WINDOWS
        void ProcesaTeclaPresionada(Windows.System.VirtualKey tecla);
        event Action<Windows.System.VirtualKey>? EventoTeclaPresionada;
#endif
    }
}
