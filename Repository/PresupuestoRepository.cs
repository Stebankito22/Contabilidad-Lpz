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
    public class PresupuestoRepository : IPresupuestoRepository
    {
        private readonly AppDbContext _context;

        public PresupuestoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PresupuestoDTO>> GetPresupuestos()
        {
            return await _context.PresupuestoLP
                .Where(p => p.Estado)
                .Select(p => p.ToPresupuestoDTO())
                .ToListAsync();
        }

        public async Task<PresupuestoDTO?> GetPresupuestoById(int id)
        {
            var presupuesto = await _context.PresupuestoLP
                .FirstOrDefaultAsync(p => p.PresupuestoId == id && p.Estado);

            return presupuesto?.ToPresupuestoDTO();
        }

        public async Task<PresupuestoDTO> CreatePresupuesto(CreatePresupuestoDTO presupuestoDto)
        {
            var presupuesto = new PresupuestoLP
            {
                DepartamentoId = presupuestoDto.DepartamentoId,
                Año = presupuestoDto.Año,
                Mes = presupuestoDto.Mes,
                MontoAsignado = presupuestoDto.MontoAsignado,
                MontoEjecutado = 0,
                Estado = true
            };

            _context.PresupuestoLP.Add(presupuesto);
            await _context.SaveChangesAsync();

            return presupuesto.ToPresupuestoDTO();
        }

        public async Task<PresupuestoDTO?> UpdatePresupuesto(int id, decimal montoEjecutado)
        {
            var presupuesto = await _context.PresupuestoLP
                .FirstOrDefaultAsync(p => p.PresupuestoId == id && p.Estado);

            if (presupuesto == null) return null;

            presupuesto.MontoEjecutado = montoEjecutado;
            await _context.SaveChangesAsync();

            return presupuesto.ToPresupuestoDTO();
        }

        public async Task<PresupuestoDTO?> GetPresupuestoByDepartamentoPeriodo(int departamentoId, int año, int mes)
        {
            var presupuesto = await _context.PresupuestoLP
                .FirstOrDefaultAsync(p => p.DepartamentoId == departamentoId &&
                                         p.Año == año &&
                                         p.Mes == mes &&
                                         p.Estado);

            return presupuesto?.ToPresupuestoDTO();
        }

        public async Task<bool> ValidarPresupuesto(int departamentoId, decimal montoSolicitado, int año, int mes)
        {
            var presupuesto = await GetPresupuestoByDepartamentoPeriodo(departamentoId, año, mes);

            if (presupuesto == null) return false;

            return presupuesto.MontoDisponible >= montoSolicitado;
        }
    }
}