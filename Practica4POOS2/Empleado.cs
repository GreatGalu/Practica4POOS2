using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica4POOS2
{
    internal class Empleado
    {
        public string Nombre { get; set; }
        public string Puesto { get; set; }

        public Empleado(string nombre, string puesto)
        {
            Nombre = nombre;
            Puesto = puesto;
        }

        // Método virtual = permite que las clases hijas lo sobreescriban
        public virtual double CalcularSueldo()
        {
            return 0;
        }

        public virtual string ObtenerInfo()
        {
            return $"Nombre: {Nombre} | Puesto: {Puesto}";
        }
    }
}