using System.Text;
using System.Text.Json;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class PermisoService : IPermisoService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PermisoService> _logger;

        public PermisoService(IHttpClientFactory httpClientFactory, ILogger<PermisoService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
            _logger = logger;
        }

        public async Task<List<PermisoModel>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/permisos");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var permisos = JsonSerializer.Deserialize<List<PermisoModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return permisos ?? new List<PermisoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo permisos");
                return new List<PermisoModel>();
            }
        }

        public async Task<PermisoModel?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/permisos/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var permiso = JsonSerializer.Deserialize<PermisoModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return permiso;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo permiso con ID: {Id}", id);
                return null;
            }
        }

        public async Task<PermisoModel?> GetByClaveAsync(string clave)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/permisos/clave/{clave}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var permiso = JsonSerializer.Deserialize<PermisoModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return permiso;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo permiso con clave: {Clave}", clave);
                return null;
            }
        }

        public async Task<PermisoModel> CreateAsync(PermisoModel permiso)
        {
            try
            {
                var json = JsonSerializer.Serialize(permiso);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/permisos", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var createdPermiso = JsonSerializer.Deserialize<PermisoModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return createdPermiso ?? permiso;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando permiso");
                throw;
            }
        }

        public async Task<PermisoModel> UpdateAsync(PermisoModel permiso)
        {
            try
            {
                var json = JsonSerializer.Serialize(permiso);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/permisos/{permiso.Id}", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var updatedPermiso = JsonSerializer.Deserialize<PermisoModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return updatedPermiso ?? permiso;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando permiso");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/permisos/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando permiso con ID: {Id}", id);
                return false;
            }
        }

        public async Task<List<PermisoModel>> GetPermisosByRolAsync(int rolId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/permisos/rol/{rolId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var permisos = JsonSerializer.Deserialize<List<PermisoModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return permisos ?? new List<PermisoModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo permisos del rol: {RolId}", rolId);
                return new List<PermisoModel>();
            }
        }
    }
} 