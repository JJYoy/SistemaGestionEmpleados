using System;
using System.Collections.Generic;
using System.Text;

namespace Empleado.Model
{
    public class EmpleadoPorHoras : EmpleadoBase
    {
        public double TarifaHora { get; set; }
        public int HorasTrabajadas { get; set; }

        public EmpleadoPorHoras(string nombre, string depto, double tarifa, int horas)
        {
            Nombre = nombre; Departamento = depto; TarifaHora = tarifa; HorasTrabajadas = horas;
        }

        public override double CalcularSalario() => TarifaHora * HorasTrabajadas;
    }
}
