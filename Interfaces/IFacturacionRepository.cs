using Contabilidad.DTOs;

namespace Contabilidad.Interfaces
{
    public interface IFacturacionRepository
    {
        Task<IEnumerable<FacturacionDTO>> GetFacturas();
        Task<FacturacionDTO?> GetFacturaById(int id);
        Task<FacturacionDTO> CreateFactura(CreateFacturacionDTO facturaDto);
        Task<FacturacionDTO?> AnularFactura(int id);
        Task<IEnumerable<FacturacionDTO>> GetFacturasPorEmpleado(int empleadoId);
    }
}
