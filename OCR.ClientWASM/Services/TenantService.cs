using System.Text;
using System.Text.Json;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class TenantService : ITenantService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TenantService> _logger;

        public TenantService(IHttpClientFactory httpClientFactory, ILogger<TenantService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
            _logger = logger;
        }

        public async Task<List<TenantModel>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/tenant");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var tenants = JsonSerializer.Deserialize<List<TenantModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tenants ?? new List<TenantModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tenants");
                return new List<TenantModel>();
            }
        }

        public async Task<TenantModel?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/tenant/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var tenant = JsonSerializer.Deserialize<TenantModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tenant;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tenant con ID: {Id}", id);
                return null;
            }
        }

        public async Task<TenantModel> CreateAsync(TenantModel tenant)
        {
            try
            {
                var json = JsonSerializer.Serialize(tenant);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/tenant", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var tenantCreado = JsonSerializer.Deserialize<TenantModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tenantCreado ?? throw new Exception("No se pudo crear el tenant");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando tenant");
                throw;
            }
        }

        public async Task<TenantModel> UpdateAsync(int id, TenantModel tenant)
        {
            try
            {
                var json = JsonSerializer.Serialize(tenant);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/tenant/{id}", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var tenantActualizado = JsonSerializer.Deserialize<TenantModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tenantActualizado ?? throw new Exception("No se pudo actualizar el tenant");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando tenant con ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/tenant/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando tenant con ID: {Id}", id);
                return false;
            }
        }

        public async Task<TenantModel> RegisterWithAdminAsync(TenantRegistroModel tenantRegistro)
        {
            try
            {
                var json = JsonSerializer.Serialize(tenantRegistro);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/tenant/registro", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var tenantCreado = JsonSerializer.Deserialize<TenantModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tenantCreado ?? throw new Exception("No se pudo registrar el tenant");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registrando tenant con admin");
                throw;
            }
        }

        public async Task<bool> ActivateAsync(int id)
        {
            try
            {
                var response = await _httpClient.PutAsync($"/api/tenant/{id}/activate", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activando tenant con ID: {Id}", id);
                return false;
            }
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            try
            {
                var response = await _httpClient.PutAsync($"/api/tenant/{id}/deactivate", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error desactivando tenant con ID: {Id}", id);
                return false;
            }
        }
    }
}