using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2
{
    public class Enumerables
    {
        public enum Palos
        {
            Corazones,
            Diamantes,
            Tréboles,
            Picas
        }

        public enum  GrupoCarta
        {
            CartaAlta = 1,
            CartaBaja = -1
        }

        public enum CodigoCarta
        {
            _CartaA = 1,
            _Carta2 = 2,
            _Carta3 = 3,
            _Carta4 = 4,
            _Carta5 = 5,
            _Carta6 = 6,
            _Carta7 = 7,
            _Carta8 = 8,
            _Carta9 = 9,
            _Carta10 = 10,
            _CartaJ = 11,
            _CartaQ = 12,
            _CartaK = 13,
        }

        public enum GrupoCartaBaja
        {
            Inicio = 2,
            Fin = 5
        }
        public enum GrupoCartaAlta
        {
            Inicio = 10,
            Fin = 13
        }

    }
}
