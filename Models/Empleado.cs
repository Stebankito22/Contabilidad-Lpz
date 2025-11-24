using System.ComponentModel.DataAnnotations;

namespace Contabilidad.Models
{
    public class Empleado
    {
        [Key]
        public int EmpleadoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CI { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        [Required]
        public int DepartamentoId { get; set; }

        public bool Estado { get; set; } = true;
    }
}
