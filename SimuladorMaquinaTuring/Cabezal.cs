using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorMaquinaTuring
{
    public class Cabezal
    {
        public int Posicion { get; private set; }
        private Cinta _cintaAsignada;
        public Cabezal(Cinta cinta, int posicionInicial)
        {
            _cintaAsignada = cinta;
            Posicion = posicionInicial;
            if (Posicion < 0) Posicion = 0;
        }

        public void MoverDerecha()
        {
            Posicion++;
            _cintaAsignada.LeerCelda(Posicion);
        }

        public void MoverIzquierda()
        {
            Posicion--;
            if (Posicion < 0)
            {
                throw new InvalidOperationException("Terminación Anormal.");
            }
        }

        public char Leer()
        {
            return _cintaAsignada.LeerCelda(Posicion);
        }

        public void Escribir(char simbolo)
        {
            _cintaAsignada.EscribirCelda(Posicion, simbolo);
        }
    }
}
