using Contabilidad.DTOs;

namespace Contabilidad.Interfaces
{
    public interface INominaRepository
    {
        Task<IEnumerable<NominaDTO>> GetNominas();
        Task<NominaDTO?> GetNominaById(int id);
        Task<NominaDTO> CreateNomina(CreateNominaDTO nominaDto);
        Task<IEnumerable<NominaDTO>> GetNominasPorEmpleado(int empleadoId);
        Task<decimal> GetTotalNominasPeriodo(DateTime periodoInicio, DateTime periodoFin);
    }
}
