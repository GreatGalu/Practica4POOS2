using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica4POOS2
{
    internal class EmpleadoFreelance : Empleado
    {
        public int HorasTrabajadas { get; set; }
        public double PagoPorHora { get; set; }

        public EmpleadoFreelance(string nombre, string puesto, int horas, double pagoPorHora)
            : base(nombre, puesto)
        {
            HorasTrabajadas = horas;
            PagoPorHora = pagoPorHora;
        }

        // Calcula diferente al EmpleadoFijo — eso es polimorfismo
        public override double CalcularSueldo()
        {
            return HorasTrabajadas * PagoPorHora;
        }

        public override string ObtenerInfo()
        {
            return base.ObtenerInfo() +
                   $" | Tipo: Freelance | Horas: {HorasTrabajadas} | Pago/Hora: {PagoPorHora} | Total: {CalcularSueldo()}";
        }
    }
}