namespace Contabilidad.DTOs
{
    public class NominaDTO
    {
        public int NominaId { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFin { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal TotalDescuentos { get; set; }
        public decimal TotalNeto { get; set; }
        public bool Estado { get; set; }
        public string? EmpleadoNombre { get; set; }
    }

    public class CreateNominaDTO
    {
        public int EmpleadoId { get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFin { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal TotalDescuentos { get; set; }
    }
}
