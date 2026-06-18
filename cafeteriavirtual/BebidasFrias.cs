using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cafeteriavirtual
{
    internal class bebidasfrias : bebida
    {
        private int CantidadHielo;

        public int cantidadHielo
        {
            get { return CantidadHielo; }
            set { CantidadHielo = value; }
        }

        public bebidasfrias(string _nombre, string _tamaño, float _precio, int _cantidadHielo) : base(_nombre, _tamaño, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        public override string Preparar()
        {
            return "Preparando un " + Nombre + " frío de tamaño " + Tamaño + " con " + CantidadHielo + " hielos";
        }

        public string Mensaje()
        {
            return Nombre + "Frío";
        }
    }
}