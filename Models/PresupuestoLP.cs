using System.ComponentModel.DataAnnotations;

namespace Contabilidad.Models
{
    public class PresupuestoLP
    {
        [Key]
        public int PresupuestoId { get; set; }

        [Required]
        public int DepartamentoId { get; set; }

        [Required]
        public int Año { get; set; }

        [Required]
        [Range(1, 12)]
        public int Mes { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal MontoAsignado { get; set; }

        public decimal MontoEjecutado { get; set; } = 0;

        public bool Estado { get; set; } = true;
    }
}
