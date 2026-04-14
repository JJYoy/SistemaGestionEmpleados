using System;
using System.Collections.Generic;
using System.Text;

namespace Empleado.Model
{
    public interface ICapacitable
    {
        void InscribirCurso(string nombreCurso);
        List<string> ObtenerCursos();
        string Nombre { get; }
    }
}
