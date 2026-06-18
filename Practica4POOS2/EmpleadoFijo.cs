using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica4POOS2
{
       internal class EmpleadoFijo : Empleado
    {
        public double SueldoBase { get; set; }
        public double Bonificacion { get; set; }

        public EmpleadoFijo(string nombre, string puesto, double sueldoBase, double bonificacion)
            : base(nombre, puesto) // Llama al constructor del padre
        {
            SueldoBase = sueldoBase;
            Bonificacion = bonificacion;
        }

        // override = sobreescribimos el método del padre
        public override double CalcularSueldo()
        {
            return SueldoBase + Bonificacion;
        }

        public override string ObtenerInfo()
        {
            return base.ObtenerInfo() +
                   $" | Tipo: Fijo | Sueldo Base: {SueldoBase} | Bonificación: {Bonificacion} | Total: {CalcularSueldo()}";
        }
    }
}