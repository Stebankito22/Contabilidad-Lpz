namespace Contabilidad.DTOs
{
    public class PresupuestoDTO
    {
        public int PresupuestoId { get; set; }
        public int DepartamentoId { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public decimal MontoAsignado { get; set; }
        public decimal MontoEjecutado { get; set; }
        public decimal MontoDisponible => MontoAsignado - MontoEjecutado;
        public bool Estado { get; set; }
    }

    public class CreatePresupuestoDTO
    {
        public int DepartamentoId { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public decimal MontoAsignado { get; set; }
    }
}
