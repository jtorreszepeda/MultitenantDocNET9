using System.Text;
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

        public async Task<RolModel?> GetByClaveAsync(string clave)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/roles/clave/{clave}");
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
                _logger.LogError(ex, "Error obteniendo rol con clave: {Clave}", clave);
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

        public async Task<RolModel> CreateAsync(RolModel rol)
        {
            try
            {
                var json = JsonSerializer.Serialize(rol);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/roles", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var createdRol = JsonSerializer.Deserialize<RolModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return createdRol ?? rol;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando rol");
                throw;
            }
        }

        public async Task<RolModel> UpdateAsync(RolModel rol)
        {
            try
            {
                var json = JsonSerializer.Serialize(rol);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/roles/{rol.Id}", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var updatedRol = JsonSerializer.Deserialize<RolModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return updatedRol ?? rol;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando rol");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/roles/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando rol con ID: {Id}", id);
                return false;
            }
        }

        public async Task<List<PermisoModel>> GetPermisosRolAsync(int rolId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/roles/{rolId}/permisos");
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

        public async Task<bool> AsignarPermisoAsync(int rolId, int permisoId)
        {
            try
            {
                var request = new { RolId = rolId, PermisoId = permisoId };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/roles/asignar-permiso", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error asignando permiso {PermisoId} al rol {RolId}", permisoId, rolId);
                return false;
            }
        }

        public async Task<bool> RemoverPermisoAsync(int rolId, int permisoId)
        {
            try
            {
                var request = new { RolId = rolId, PermisoId = permisoId };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/roles/remover-permiso", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removiendo permiso {PermisoId} del rol {RolId}", permisoId, rolId);
                return false;
            }
        }
    }
} 