using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContabilidadLaPaz.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public EmpleadosController(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
        }

        // GET: api/Empleados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpleadoDTO>>> GetEmpleados()
        {
            var empleados = await _empleadoRepository.GetEmpleados();
            return Ok(empleados);
        }

        // GET: api/Empleados/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmpleadoDTO>> GetEmpleado(int id)
        {
            var empleado = await _empleadoRepository.GetEmpleadoById(id);
            
            if (empleado == null)
            {
                return NotFound();
            }

            return Ok(empleado);
        }

        // POST: api/Empleados
        [HttpPost]
        public async Task<ActionResult<EmpleadoDTO>> PostEmpleado(CreateEmpleadoDTO empleadoDto)
        {
            var empleado = await _empleadoRepository.CreateEmpleado(empleadoDto);
            return CreatedAtAction(nameof(GetEmpleado), new { id = empleado.EmpleadoId }, empleado);
        }

        // PUT: api/Empleados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, CreateEmpleadoDTO empleadoDto)
        {
            var empleado = await _empleadoRepository.UpdateEmpleado(id, empleadoDto);
            
            if (empleado == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Empleados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var result = await _empleadoRepository.DeleteEmpleado(id);
            
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
