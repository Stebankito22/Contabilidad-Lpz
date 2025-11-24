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
    public class NominaRepository : INominaRepository
    {
        private readonly AppDbContext _context;

        public NominaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NominaDTO>> GetNominas()
        {
            return await _context.NominaLP
                .Include(n => n.Empleado)
                .Where(n => n.Estado)
                .Select(n => n.ToNominaDTO())
                .ToListAsync();
        }

        public async Task<NominaDTO?> GetNominaById(int id)
        {
            var nomina = await _context.NominaLP
                .Include(n => n.Empleado)
                .FirstOrDefaultAsync(n => n.NominaId == id && n.Estado);

            return nomina?.ToNominaDTO();
        }

        public async Task<NominaDTO> CreateNomina(CreateNominaDTO nominaDto)
        {
            var nomina = new NominaLP
            {
                EmpleadoId = nominaDto.EmpleadoId,
                PeriodoInicio = nominaDto.PeriodoInicio,
                PeriodoFin = nominaDto.PeriodoFin,
                TotalBruto = nominaDto.TotalBruto,
                TotalDescuentos = nominaDto.TotalDescuentos,
                TotalNeto = nominaDto.TotalBruto - nominaDto.TotalDescuentos,
                Estado = true
            };

            _context.NominaLP.Add(nomina);
            await _context.SaveChangesAsync();

            // Cargar datos del empleado
            await _context.Entry(nomina)
                .Reference(n => n.Empleado)
                .LoadAsync();

            return nomina.ToNominaDTO();
        }

        public async Task<IEnumerable<NominaDTO>> GetNominasPorEmpleado(int empleadoId)
        {
            return await _context.NominaLP
                .Include(n => n.Empleado)
                .Where(n => n.EmpleadoId == empleadoId && n.Estado)
                .Select(n => n.ToNominaDTO())
                .ToListAsync();
        }

        public async Task<decimal> GetTotalNominasPeriodo(DateTime periodoInicio, DateTime periodoFin)
        {
            return await _context.NominaLP
                .Where(n => n.PeriodoInicio >= periodoInicio &&
                           n.PeriodoFin <= periodoFin &&
                           n.Estado)
                .SumAsync(n => n.TotalNeto);
        }
    }
}