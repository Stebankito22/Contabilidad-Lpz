using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContabilidadLaPaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NominaController : ControllerBase
    {
        private readonly INominaRepository _nominaRepository;

        public NominaController(INominaRepository nominaRepository)
        {
            _nominaRepository = nominaRepository;
        }

        // GET: api/Nomina
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NominaDTO>>> GetNominas()
        {
            var nominas = await _nominaRepository.GetNominas();
            return Ok(nominas);
        }

        // GET: api/Nomina/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NominaDTO>> GetNomina(int id)
        {
            var nomina = await _nominaRepository.GetNominaById(id);

            if (nomina == null)
            {
                return NotFound();
            }

            return Ok(nomina);
        }

        // POST: api/Nomina
        [HttpPost]
        public async Task<ActionResult<NominaDTO>> PostNomina(CreateNominaDTO nominaDto)
        {
            var nomina = await _nominaRepository.CreateNomina(nominaDto);
            return CreatedAtAction(nameof(GetNomina), new { id = nomina.NominaId }, nomina);
        }

        // GET: api/Nomina/empleado/5
        [HttpGet("empleado/{empleadoId}")]
        public async Task<ActionResult<IEnumerable<NominaDTO>>> GetNominasPorEmpleado(int empleadoId)
        {
            var nominas = await _nominaRepository.GetNominasPorEmpleado(empleadoId);
            return Ok(nominas);
        }

        // GET: api/Nomina/total-periodo
        [HttpGet("total-periodo")]
        public async Task<ActionResult<decimal>> GetTotalNominasPeriodo([FromQuery] DateTime inicio, [FromQuery] DateTime fin)
        {
            var total = await _nominaRepository.GetTotalNominasPeriodo(inicio, fin);
            return Ok(total);
        }
    }
}