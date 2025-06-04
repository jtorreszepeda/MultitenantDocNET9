using System.Text;
using System.Text.Json;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UsuarioService> _logger;

        public UsuarioService(IHttpClientFactory httpClientFactory, ILogger<UsuarioService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
            _logger = logger;
        }

        public async Task<List<UsuarioModel>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/usuarios");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var usuarios = JsonSerializer.Deserialize<List<UsuarioModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return usuarios ?? new List<UsuarioModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo usuarios");
                return new List<UsuarioModel>();
            }
        }

        public async Task<UsuarioModel?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/usuarios/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var usuario = JsonSerializer.Deserialize<UsuarioModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return usuario;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo usuario con ID: {Id}", id);
                return null;
            }
        }

        public async Task<UsuarioModel> CreateAsync(UsuarioModel usuario)
        {
            try
            {
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/usuarios", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var usuarioCreado = JsonSerializer.Deserialize<UsuarioModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return usuarioCreado ?? throw new Exception("No se pudo crear el usuario");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando usuario");
                throw;
            }
        }

        public async Task<UsuarioModel> UpdateAsync(int id, UsuarioModel usuario)
        {
            try
            {
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/usuarios/{id}", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var usuarioActualizado = JsonSerializer.Deserialize<UsuarioModel>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return usuarioActualizado ?? throw new Exception("No se pudo actualizar el usuario");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando usuario con ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/usuarios/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando usuario con ID: {Id}", id);
                return false;
            }
        }

        public async Task<List<UsuarioModel>> GetByTenantAsync(int tenantId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/usuarios/tenant/{tenantId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var usuarios = JsonSerializer.Deserialize<List<UsuarioModel>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return usuarios ?? new List<UsuarioModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo usuarios del tenant: {TenantId}", tenantId);
                return new List<UsuarioModel>();
            }
        }

        public async Task<bool> AssignRoleAsync(int usuarioId, string roleName)
        {
            try
            {
                var content = new StringContent($"\"{roleName}\"", Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"/api/usuarios/{usuarioId}/roles", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error asignando rol {Rol} a usuario {UsuarioId}", roleName, usuarioId);
                return false;
            }
        }

        public async Task<bool> RemoveRoleAsync(int usuarioId, string roleName)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/usuarios/{usuarioId}/roles/{roleName}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removiendo rol {Rol} de usuario {UsuarioId}", roleName, usuarioId);
                return false;
            }
        }

        // Implementación de nuevos métodos para gestión de roles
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

        public async Task<List<RolModel>> GetUserRolesAsync(int usuarioId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/usuarios/roles/{usuarioId}");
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
                _logger.LogError(ex, "Error obteniendo roles del usuario {UsuarioId}", usuarioId);
                return new List<RolModel>();
            }
        }

        public async Task<bool> AssignRoleToUserAsync(int usuarioId, int rolId)
        {
            try
            {
                var request = new { UsuarioId = usuarioId, RolId = rolId };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/usuarios/asignar-rol", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error asignando rol {RolId} a usuario {UsuarioId}", rolId, usuarioId);
                return false;
            }
        }

        public async Task<bool> RemoveRoleFromUserAsync(int usuarioId, int rolId)
        {
            try
            {
                var request = new { UsuarioId = usuarioId, RolId = rolId };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/usuarios/remover-rol", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removiendo rol {RolId} de usuario {UsuarioId}", rolId, usuarioId);
                return false;
            }
        }
    }
}