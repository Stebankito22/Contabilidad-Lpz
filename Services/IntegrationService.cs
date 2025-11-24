using System.Text.Json;

namespace ContabilidadLaPaz.API.Services
{
    public interface IIntegrationService
    {
        Task<EmpleadoExternoDTO?> GetEmpleadoFromRRHH(int empleadoId);
        Task<bool> ValidarVentaFromVentas(int ventaId);
    }

    public class IntegrationService : IIntegrationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<IntegrationService> _logger;

        public IntegrationService(IHttpClientFactory httpClientFactory, ILogger<IntegrationService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<EmpleadoExternoDTO?> GetEmpleadoFromRRHH(int empleadoId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("RRHHLP");
                var response = await client.GetAsync($"api/empleados/{empleadoId}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var empleado = JsonSerializer.Deserialize<EmpleadoExternoDTO>(jsonResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return empleado;
                }

                _logger.LogWarning("Error al obtener empleado desde RRHH: {StatusCode}", response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al conectar con RRHH");
                return null;
            }
        }

        public async Task<bool> ValidarVentaFromVentas(int ventaId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("VentasLP");
                var response = await client.GetAsync($"api/ventas/{ventaId}/validar");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al conectar con Ventas LP");
                return false;
            }
        }
    }

    public class EmpleadoExternoDTO
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string CI { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
    }
}