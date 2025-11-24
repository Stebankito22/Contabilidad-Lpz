using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class FacturacionController : ControllerBase
{
    private readonly IFacturacionRepository _facturacionRepository;

    public FacturacionController(IFacturacionRepository facturacionRepository)
    {
        _facturacionRepository = facturacionRepository;
    }

    // GET: api/Facturacion
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacturacionDTO>>> GetFacturas()
    {
        var facturas = await _facturacionRepository.GetFacturas();
        return Ok(facturas);
    }

    // GET: api/Facturacion/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FacturacionDTO>> GetFactura(int id)
    {
        var factura = await _facturacionRepository.GetFacturaById(id);

        if (factura == null)
        {
            return NotFound();
        }

        return Ok(factura);
    }

    // POST: api/Facturacion
    [HttpPost]
    public async Task<ActionResult<FacturacionDTO>> PostFactura(CreateFacturacionDTO facturaDto)
    {
        var factura = await _facturacionRepository.CreateFactura(facturaDto);
        return CreatedAtAction(nameof(GetFactura), new { id = factura.FacturaId }, factura);
    }

    // PUT: api/Facturacion/5/anular
    [HttpPut("{id}/anular")]
    public async Task<ActionResult<FacturacionDTO>> AnularFactura(int id)
    {
        var factura = await _facturacionRepository.AnularFactura(id);

        if (factura == null)
        {
            return NotFound();
        }

        return Ok(factura);
    }

    // GET: api/Facturacion/empleado/5
    [HttpGet("empleado/{empleadoId}")]
    public async Task<ActionResult<IEnumerable<FacturacionDTO>>> GetFacturasPorEmpleado(int empleadoId)
    {
        var facturas = await _facturacionRepository.GetFacturasPorEmpleado(empleadoId);
        return Ok(facturas);
    }
}
