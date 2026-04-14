using System;
using System.Collections.Generic;
using System.Text;

namespace Empleado.Model
{
    public class Comisionista : EmpleadoBase, ICapacitable
    {
        public double SalarioBase { get; set; }
        public double TotalVentas { get; set; }
        public double PorcentajeComision { get; set; }
        private List<string> cursos = new List<string>();

        public Comisionista(string nombre, string depto, double baseS, double ventas, double porc)
        {
            Nombre = nombre; Departamento = depto;
            SalarioBase = baseS; TotalVentas = ventas; PorcentajeComision = porc;
        }

        public override double CalcularSalario() => SalarioBase + (TotalVentas * (PorcentajeComision / 100));
        public void InscribirCurso(string curso) => cursos.Add(curso);
        public List<string> ObtenerCursos() => cursos;
    }
}
