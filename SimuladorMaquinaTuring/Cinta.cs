using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorMaquinaTuring
{
    public class Cinta
    {
        private List<char> _celdas;

        public Cinta(string cadenaInicial)
        {
            _celdas = new List<char>(cadenaInicial.ToCharArray());
            if (_celdas.Count == 0) _celdas.Add('∆');
        }

        public char LeerCelda(int indice)
        {
            AsegurarEspacioDerecha(indice);
            return _celdas[indice];
        }

        public void EscribirCelda(int indice, char simbolo)
        {
            AsegurarEspacioDerecha(indice);
            _celdas[indice] = simbolo;
        }

        // Solo crece hacia la derecha
        private void AsegurarEspacioDerecha(int indice)
        {
            while (indice >= _celdas.Count)
            {
                _celdas.Add('∆'); 
            }
        }

        public string ObtenerContenido()
        {
            return new string(_celdas.ToArray());
        }
    }
}
