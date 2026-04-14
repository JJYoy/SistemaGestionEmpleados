namespace Empleado.Model
{
    public abstract class EmpleadoBase
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }

        
        public abstract double CalcularSalario();

        public virtual string GenerarReporte()
        {
            return $"[{Id}] {Nombre} | {Departamento} | Salario: {CalcularSalario():C}";
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
