using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Empleado.Model
{
    public class EmpleadoTiempoCompleto : EmpleadoBase, IEvaluable
    {
        public double SalarioMensual { get; set; }
        private List<double> notas = new List<double>();

        public EmpleadoTiempoCompleto(string nombre, string depto, double salario)
        {
            Nombre = nombre; Departamento = depto; SalarioMensual = salario;
        }

        public override double CalcularSalario() => SalarioMensual;
        public void RegistrarNota(double nota) => notas.Add(nota);
        public double ObtenerPromedio() => notas.Any() ? notas.Average() : 0;
    }
}
