using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContabilidadLaPaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PresupuestoController : ControllerBase
    {
        private readonly IPresupuestoRepository _presupuestoRepository;

        public PresupuestoController(IPresupuestoRepository presupuestoRepository)
        {
            _presupuestoRepository = presupuestoRepository;
        }

        // GET: api/Presupuesto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PresupuestoDTO>>> GetPresupuestos()
        {
            var presupuestos = await _presupuestoRepository.GetPresupuestos();
            return Ok(presupuestos);
        }

        // GET: api/Presupuesto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PresupuestoDTO>> GetPresupuesto(int id)
        {
            var presupuesto = await _presupuestoRepository.GetPresupuestoById(id);

            if (presupuesto == null)
            {
                return NotFound();
            }

            return Ok(presupuesto);
        }

        // POST: api/Presupuesto
        [HttpPost]
        public async Task<ActionResult<PresupuestoDTO>> PostPresupuesto(CreatePresupuestoDTO presupuestoDto)
        {
            var presupuesto = await _presupuestoRepository.CreatePresupuesto(presupuestoDto);
            return CreatedAtAction(nameof(GetPresupuesto), new { id = presupuesto.PresupuestoId }, presupuesto);
        }

        // PUT: api/Presupuesto/5/ejecutar
        [HttpPut("{id}/ejecutar")]
        public async Task<ActionResult<PresupuestoDTO>> EjecutarPresupuesto(int id, [FromBody] decimal montoEjecutado)
        {
            var presupuesto = await _presupuestoRepository.UpdatePresupuesto(id, montoEjecutado);

            if (presupuesto == null)
            {
                return NotFound();
            }

            return Ok(presupuesto);
        }

        // GET: api/Presupuesto/validar
        [HttpGet("validar")]
        public async Task<ActionResult<bool>> ValidarPresupuesto(
            [FromQuery] int departamentoId,
            [FromQuery] decimal monto,
            [FromQuery] int año,
            [FromQuery] int mes)
        {
            var valido = await _presupuestoRepository.ValidarPresupuesto(departamentoId, monto, año, mes);
            return Ok(valido);
        }

        // GET: api/Presupuesto/departamento/1/2024/1
        [HttpGet("departamento/{departamentoId}/{año}/{mes}")]
        public async Task<ActionResult<PresupuestoDTO>> GetPresupuestoDepartamento(int departamentoId, int año, int mes)
        {
            var presupuesto = await _presupuestoRepository.GetPresupuestoByDepartamentoPeriodo(departamentoId, año, mes);

            if (presupuesto == null)
            {
                return NotFound();
            }

            return Ok(presupuesto);
        }
    }
}