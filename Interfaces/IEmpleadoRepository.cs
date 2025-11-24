using Contabilidad.DTOs;
using Contabilidad.Models;

namespace Contabilidad.Interfaces
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<EmpleadoDTO>> GetEmpleados();
        Task<EmpleadoDTO?> GetEmpleadoById(int id);
        Task<EmpleadoDTO> CreateEmpleado(CreateEmpleadoDTO empleadoDto);
        Task<EmpleadoDTO?> UpdateEmpleado(int id, CreateEmpleadoDTO empleadoDto);
        Task<bool> DeleteEmpleado(int id);
    }
}
