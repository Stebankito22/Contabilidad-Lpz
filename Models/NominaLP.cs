using System.ComponentModel.DataAnnotations;

namespace Contabilidad.Models
{
    public class NominaLP
    {
        [Key]
        public int NominaId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFin { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal TotalBruto { get; set; }

        public decimal TotalDescuentos { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal TotalNeto { get; set; }

        public bool Estado { get; set; } = true;

        // Navigation property
        public Empleado? Empleado { get; set; }
    }
