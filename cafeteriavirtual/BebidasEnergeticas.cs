using cafeteriavirtual;
using System;

namespace cafeteriavirtual
{
    internal class bebidasEnergeticas : bebida
    {
        private int cafeina;

        public int Cafeina
        {
            get { return cafeina; }
            set
            {
                if (value >= 0)
                    cafeina = value;
                else
                    cafeina = 0;
            }
        }

        public bebidasEnergeticas(
            string nombre,
            string tamaño,
            float precio,
            int cafeina)
            : base(nombre, tamaño, precio)
        {
            Cafeina = cafeina;
        }

        public override string Preparar()
        {
            return $"Preparando bebida energética {Nombre} tamaño {Tamaño}";
        }

        public string Mensaje()
        {
            return $"{Nombre} contiene {Cafeina} mg de cafeína";
        }
    }
}

