using System;
using System.Collections.Generic;
using System.Text;

namespace Empleado.Model
{
    public interface IEvaluable
    {
        void RegistrarNota(double nota);
        double ObtenerPromedio();
        string Nombre { get; } 
    }
}
