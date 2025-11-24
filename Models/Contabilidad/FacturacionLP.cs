namespace Contabilidad.Models.Contabilidad
{
    // Models/Contabilidad/FacturacionLP.cs
    public class FacturacionLP
    {
        public int FacturaId { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaEmision { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteNit { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoIva { get; set; }
        public string CodigoControl { get; set; }
        public string Estado { get; set; } // Pendiente, Pagada, Anulada

        // Navigation properties
        public Empleado Empleado { get; set; }
    }

    // Models/Contabilidad/TransaccionContableLP.cs
    public class TransaccionContableLP
    {
        public int TransaccionId { get; set; }
        public string Tipo { get; set; } // Ingreso, Egreso
        public DateTime FechaTransaccion { get; set; }
        public string Concepto { get; set; }
        public decimal Monto { get; set; }
        public string CuentaContable { get; set; }
        public int? ReferenciaNominaId { get; set; }
        public int? ReferenciaFacturaId { get; set; }
        public int Estado { get; set; }

        // Navigation properties
        public Nomina Nomina { get; set; }
        public FacturacionLP Factura { get; set; }
    }

    // Models/Contabilidad/ImpuestosLP.cs
    public class ImpuestosLP
    {
        public int ImpuestoId { get; set; }
        public string TipoImpuesto { get; set; }
        public DateTime Periodo { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Estado { get; set; } // Pendiente, Pagado
        public int? TransaccionId { get; set; }

        // Navigation properties
        public TransaccionContableLP Transaccion { get; set; }
    }
}
