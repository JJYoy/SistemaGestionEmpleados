using System.Collections.Generic;
using Empleado.Model;

namespace Empleado.BL
{
    public class GestorEmpleados
    {
        
        private List<EmpleadoBase> listaPrincipal = new List<EmpleadoBase>();
        private int contadorId = 1;

        
        public void RegistrarEmpleado(EmpleadoBase nuevoEmpleado)
        {
            nuevoEmpleado.Id = contadorId++;
            listaPrincipal.Add(nuevoEmpleado);
        }

        public List<EmpleadoBase> ObtenerTodos() => listaPrincipal;

        
        public List<IEvaluable> ObtenerSoloEvaluables()
        {
            var filtrados = new List<IEvaluable>();
            foreach (var emp in listaPrincipal)
            {
                if (emp is IEvaluable evaluable)
                {
                    filtrados.Add(evaluable);
                }
            }
            return filtrados;
        }

        
        public List<ICapacitable> ObtenerSoloCapacitables()
        {
            var filtrados = new List<ICapacitable>();
            foreach (var emp in listaPrincipal)
            {
                if (emp is ICapacitable capacitable)
                {
                    filtrados.Add(capacitable);
                }
            }
            return filtrados;
        }
    }
}