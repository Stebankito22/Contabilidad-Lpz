using System.ComponentModel.DataAnnotations;

namespace Contabilidad.Models
{
    public class FacturacionLP
    {
        [Key]
        public int FacturaId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [Required]
        [StringLength(20)]
        public string NumeroFactura { get; set; } = string.Empty;

        public DateTime FechaEmision { get; set; }

        [Required]
        [StringLength(100)]
        public string ClienteNombre { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ClienteNIT { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal MontoTotal { get; set; }

        public decimal MontoIVA { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Pagada, Anulada

        // Navigation property
        public Empleado? Empleado { get; set; }
    }
}
