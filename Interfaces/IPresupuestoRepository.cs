using Contabilidad.DTOs;

namespace Contabilidad.Interfaces
{
    public interface IPresupuestoRepository
    {
        Task<IEnumerable<PresupuestoDTO>> GetPresupuestos();
        Task<PresupuestoDTO?> GetPresupuestoById(int id);
        Task<PresupuestoDTO> CreatePresupuesto(CreatePresupuestoDTO presupuestoDto);
        Task<PresupuestoDTO?> UpdatePresupuesto(int id, decimal montoEjecutado);
        Task<PresupuestoDTO?> GetPresupuestoByDepartamentoPeriodo(int departamentoId, int año, int mes);
        Task<bool> ValidarPresupuesto(int departamentoId, decimal montoSolicitado, int año, int mes);
    }
}
