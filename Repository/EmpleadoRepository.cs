// Repository/EmpleadoRepository.cs
using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using Contabilidad.Models;
using ContabilidadLaPaz.API.Data;
using ContabilidadLaPaz.API.DTOs;
using ContabilidadLaPaz.API.Interfaces;
using ContabilidadLaPaz.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ContabilidadLaPaz.API.Repository
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly AppDbContext _context;

        public EmpleadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmpleadoDTO>> GetEmpleados()
        {
            return await _context.Empleados
                .Where(e => e.Estado)
                .Select(e => e.ToEmpleadoDTO())
                .ToListAsync();
        }

        public async Task<EmpleadoDTO?> GetEmpleadoById(int id)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.EmpleadoId == id && e.Estado);

            return empleado?.ToEmpleadoDTO();
        }

        public async Task<EmpleadoDTO> CreateEmpleado(CreateEmpleadoDTO empleadoDto)
        {
            var empleado = new Empleado
            {
                Nombre = empleadoDto.Nombre,
                Apellido = empleadoDto.Apellido,
                CI = empleadoDto.CI,
                FechaNacimiento = empleadoDto.FechaNacimiento,
                DepartamentoId = empleadoDto.DepartamentoId,
                Estado = true
            };

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return empleado.ToEmpleadoDTO();
        }

        public async Task<EmpleadoDTO?> UpdateEmpleado(int id, CreateEmpleadoDTO empleadoDto)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.EmpleadoId == id && e.Estado);

            if (empleado == null) return null;

            empleado.Nombre = empleadoDto.Nombre;
            empleado.Apellido = empleadoDto.Apellido;
            empleado.CI = empleadoDto.CI;
            empleado.FechaNacimiento = empleadoDto.FechaNacimiento;
            empleado.DepartamentoId = empleadoDto.DepartamentoId;

            await _context.SaveChangesAsync();

            return empleado.ToEmpleadoDTO();
        }

        public async Task<bool> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.EmpleadoId == id && e.Estado);

            if (empleado == null) return false;

            empleado.Estado = false;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}