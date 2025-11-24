using Contabilidad.DTOs;
using Contabilidad.Interfaces;
using ContabilidadLaPaz.API.Data;

public class FacturacionRepository : IFacturacionRepository
{
    private readonly AppDbContext _context;

    public FacturacionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FacturacionDTO>> GetFacturas()
    {
        return await _context.FacturacionLP
            .Include(f => f.Empleado)
            .Select(f => f.ToFacturacionDTO())
            .ToListAsync();
    }

    public async Task<FacturacionDTO?> GetFacturaById(int id)
    {
        var factura = await _context.FacturacionLP
            .Include(f => f.Empleado)
            .FirstOrDefaultAsync(f => f.FacturaId == id);

        return factura?.ToFacturacionDTO();
    }

    public async Task<FacturacionDTO> CreateFactura(CreateFacturacionDTO facturaDto)
    {
        // Generar número de factura automático
        var ultimaFactura = await _context.FacturacionLP
            .OrderByDescending(f => f.FacturaId)
            .FirstOrDefaultAsync();

        var numeroFactura = ultimaFactura == null ?
            "FAC-LP-000001" :
            $"FAC-LP-{(int.Parse(ultimaFactura.NumeroFactura.Split('-')[2]) + 1):D6}";

        var factura = new FacturacionLP
        {
            EmpleadoId = facturaDto.EmpleadoId,
            NumeroFactura = numeroFactura,
            FechaEmision = DateTime.Now,
            ClienteNombre = facturaDto.ClienteNombre,
            ClienteNIT = facturaDto.ClienteNIT,
            MontoTotal = facturaDto.MontoTotal,
            MontoIVA = facturaDto.MontoTotal * 0.13m, // 13% IVA Bolivia
            Estado = "Pagada"
        };

        _context.FacturacionLP.Add(factura);
        await _context.SaveChangesAsync();

        // Cargar datos del empleado para el DTO
        await _context.Entry(factura)
            .Reference(f => f.Empleado)
            .LoadAsync();

        return factura.ToFacturacionDTO();
    }

    public async Task<FacturacionDTO?> AnularFactura(int id)
    {
        var factura = await _context.FacturacionLP
            .Include(f => f.Empleado)
            .FirstOrDefaultAsync(f => f.FacturaId == id && f.Estado != "Anulada");

        if (factura == null) return null;

        factura.Estado = "Anulada";
        await _context.SaveChangesAsync();

        return factura.ToFacturacionDTO();
    }

    public async Task<IEnumerable<FacturacionDTO>> GetFacturasPorEmpleado(int empleadoId)
    {
        return await _context.FacturacionLP
            .Include(f => f.Empleado)
            .Where(f => f.EmpleadoId == empleadoId)
            .Select(f => f.ToFacturacionDTO())
            .ToListAsync();
    }
}
