using Contabilidad.DTOs;
using Contabilidad.Models;

namespace ContabilidadLaPaz.API.Mappers
{
    public static class EmpleadoMappers
    {
        public static EmpleadoDTO ToEmpleadoDTO(this Empleado empleado)
        {
            return new EmpleadoDTO
            {
                EmpleadoId = empleado.EmpleadoId,
                Nombre = empleado.Nombre,
                Apellido = empleado.Apellido,
                CI = empleado.CI,
                FechaNacimiento = empleado.FechaNacimiento,
                DepartamentoId = empleado.DepartamentoId,
                Estado = empleado.Estado
            };
        }
    }

    public static class FacturacionMappers
    {
        public static FacturacionDTO ToFacturacionDTO(this FacturacionLP factura)
        {
            return new FacturacionDTO
            {
                FacturaId = factura.FacturaId,
                EmpleadoId = factura.EmpleadoId,
                NumeroFactura = factura.NumeroFactura,
                FechaEmision = factura.FechaEmision,
                ClienteNombre = factura.ClienteNombre,
                ClienteNIT = factura.ClienteNIT,
                MontoTotal = factura.MontoTotal,
                MontoIVA = factura.MontoIVA,
                Estado = factura.Estado,
                EmpleadoNombre = factura.Empleado != null ?
                    $"{factura.Empleado.Nombre} {factura.Empleado.Apellido}" : string.Empty
            };
        }
    }

    public static class NominaMappers
    {
        public static NominaDTO ToNominaDTO(this NominaLP nomina)
        {
            return new NominaDTO
            {
                NominaId = nomina.NominaId,
                EmpleadoId = nomina.EmpleadoId,
                PeriodoInicio = nomina.PeriodoInicio,
                PeriodoFin = nomina.PeriodoFin,
                TotalBruto = nomina.TotalBruto,
                TotalDescuentos = nomina.TotalDescuentos,
                TotalNeto = nomina.TotalNeto,
                Estado = nomina.Estado,
                EmpleadoNombre = nomina.Empleado != null ?
                    $"{nomina.Empleado.Nombre} {nomina.Empleado.Apellido}" : string.Empty
            };
        }
    }

    public static class PresupuestoMappers
    {
        public static PresupuestoDTO ToPresupuestoDTO(this PresupuestoLP presupuesto)
        {
            return new PresupuestoDTO
            {
                PresupuestoId = presupuesto.PresupuestoId,
                DepartamentoId = presupuesto.DepartamentoId,
                Año = presupuesto.Año,
                Mes = presupuesto.Mes,
                MontoAsignado = presupuesto.MontoAsignado,
                MontoEjecutado = presupuesto.MontoEjecutado,
                Estado = presupuesto.Estado
            };
        }
    }
}