using System.Text.Json;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class RolService : IRolService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<RolService> _logger;

        public RolService(IHttpClientFactory httpClientFactory, ILogger<RolService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
            _logger = logger;
        }

        public async Task<List<RolModel>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/roles");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var roles = JsonSerializer.Deserialize<List<RolModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return roles ?? new List<RolModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo roles");
                return new List<RolModel>();
            }
        }

        public async Task<RolModel?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/roles/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var rol = JsonSerializer.Deserialize<RolModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return rol;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo rol con ID: {Id}", id);
                return null;
            }
        }

        public async Task<List<RolModel>> GetAvailableRolesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/roles/available");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var roles = JsonSerializer.Deserialize<List<RolModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return roles ?? new List<RolModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo roles disponibles");
                return new List<RolModel>();
            }
        }
    }
} 