namespace Contabilidad.DTOs
{
    public class FacturacionDTO
    {
        public int FacturaId { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime FechaEmision { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteNIT { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
        public decimal MontoIVA { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? EmpleadoNombre { get; set; }
    }

    public class CreateFacturacionDTO
    {
        public int EmpleadoId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteNIT { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
    }
