namespace Contabilidad.Models
{
    // Models/Persona.cs
    public class Persona
    {
        public int PersonaId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Ci { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int SexoId { get; set; }
        public int Estado { get; set; }

        // Navigation properties
        public Sexo Sexo { get; set; }
        public ICollection<Telefono> Telefonos { get; set; }
        public ICollection<HistorialDireccion> Direcciones { get; set; }
        public Empleado Empleado { get; set; }
    }

    // Models/Empleado.cs
    public class Empleado
    {
        public int EmpleadoId { get; set; }
        public int PersonaId { get; set; }
        public int DepartamentoEmpresaId { get; set; }
        public int Estado { get; set; }

        // Navigation properties
        public Persona Persona { get; set; }
        public DepartamentoEmpresa DepartamentoEmpresa { get; set; }
        public ICollection<HistorialPuesto> HistorialPuestos { get; set; }
        public ICollection<Nomina> Nominas { get; set; }
    }

    // Models/Nomina.cs
    public class Nomina
    {
        public int NominaId { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFin { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal TotalDescuentos { get; set; }
        public decimal TotalNeto { get; set; }
        public int Estado { get; set; }

        // Navigation properties
        public Empleado Empleado { get; set; }
        public ICollection<DetalleNomina> Detalles { get; set; }
    }
}
