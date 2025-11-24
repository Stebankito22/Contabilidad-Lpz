using System.Text.Json;

namespace ContabilidadLaPaz.API.Services
{
    public interface IVentasLPIntegrationService
    {
        Task<decimal> GetTotalVentasDelDia(DateTime fecha);
        Task<IEnumerable<VentaDiariaDTO>> GetVentasDetalladas(DateTime fecha);
    }

    public class VentasLPIntegrationService : IVentasLPIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<VentasLPIntegrationService> _logger;

        public VentasLPIntegrationService(HttpClient httpClient, ILogger<VentasLPIntegrationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetTotalVentasDelDia(DateTime fecha)
        {
            try
            {
                var response = await _httpClient.GetAsync($"ventas/cierre-diario/{fecha:yyyy-MM-dd}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var ventaData = JsonSerializer.Deserialize<VentaCierreDTO>(jsonResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return ventaData?.TotalVendido ?? 0;
                }

                _logger.LogWarning("Error al obtener ventas del día: {StatusCode}", response.StatusCode);
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al conectar con servicio de Ventas LP");
                return 0;
            }
        }

        public async Task<IEnumerable<VentaDiariaDTO>> GetVentasDetalladas(DateTime fecha)
        {
            // Implementación similar para obtener ventas detalladas
            return new List<VentaDiariaDTO>();
        }
    }

    public class VentaCierreDTO
    {
        public DateTime Fecha { get; set; }
        public decimal TotalVendido { get; set; }
        public Dictionary<string, decimal> Desglose { get; set; } = new();
    }

    public class VentaDiariaDTO
    {
        public int VentaId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}