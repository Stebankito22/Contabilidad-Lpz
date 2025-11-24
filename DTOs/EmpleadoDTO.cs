namespace Contabilidad.DTOs
{
    public class EmpleadoDTO
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string CI { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int DepartamentoId { get; set; }
        public bool Estado { get; set; }
    }
    public class CreateEmpleadoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string CI { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int DepartamentoId { get; set; }
    }
}
