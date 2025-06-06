using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ILogger<AuthService> _logger;

        private const string TOKEN_KEY = "authToken";
        private const string USER_KEY = "currentUser";
        private const string TENANT_KEY = "currentTenant";

        public event Action<bool>? AuthenticationStateChanged;

        public AuthService(
            IHttpClientFactory httpClientFactory,
            ILocalStorageService localStorage,
            AuthenticationStateProvider authStateProvider,
            ILogger<AuthService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
            _logger = logger;
        }

        #region Login/Logout Methods

        public async Task<bool> LoginAsync(LoginDto loginRequest)
        {
            try
            {
                var json = JsonSerializer.Serialize(loginRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (loginResponse?.Success == true)
                    {
                        // Convertir UsuarioInfo a UsuarioModel
                        var usuarioModel = new UsuarioModel
                        {
                            Id = loginResponse.Usuario.Id,
                            Email = loginResponse.Usuario.Email,
                            Nombre = loginResponse.Usuario.Nombre,
                            Apellido = loginResponse.Usuario.Apellido,
                            Activo = true,
                            TenantNombre = loginResponse.Tenant.Nombre,
                            Roles = loginResponse.Roles
                        };

                        // Convertir TenantInfo a TenantModel
                        var tenantModel = new TenantModel
                        {
                            Id = loginResponse.Tenant.Id,
                            Nombre = loginResponse.Tenant.Nombre,
                            Activo = true
                        };

                        // Guardar el token y datos
                        await _localStorage.SetItemAsync(TOKEN_KEY, loginResponse.Token);
                        await _localStorage.SetItemAsync(USER_KEY, usuarioModel);
                        await _localStorage.SetItemAsync(TENANT_KEY, tenantModel);

                        // Configurar el HttpClient con el token
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", loginResponse.Token);

                        // Notificar cambio de estado de autenticación
                        await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(loginResponse.Token);
                        AuthenticationStateChanged?.Invoke(true);

                        _logger.LogInformation("Login exitoso para usuario: {Email}", loginRequest.Email);
                        return true;
                    }
                }

                _logger.LogWarning("Login fallido para usuario: {Email}", loginRequest.Email);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el login para usuario: {Email}", loginRequest.Email);
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                // Limpiar el almacenamiento local
                await _localStorage.RemoveItemAsync(TOKEN_KEY);
                await _localStorage.RemoveItemAsync(USER_KEY);
                await _localStorage.RemoveItemAsync(TENANT_KEY);

                // Limpiar headers del HttpClient
                _httpClient.DefaultRequestHeaders.Authorization = null;

                // Notificar cambio de estado de autenticación
                await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsLoggedOut();
                AuthenticationStateChanged?.Invoke(false);

                _logger.LogInformation("Logout exitoso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el logout");
            }
        }

        #endregion

        #region Token Management

        public async Task<string?> GetTokenAsync()
        {
            try
            {
                return await _localStorage.GetItemAsync<string>(TOKEN_KEY);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> IsTokenValidAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                    return false;

                return !IsTokenExpired(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validando token");
                return false;
            }
        }

        public List<Claim> GetClaimsFromToken(string token)
        {
            try
            {
                // Decodificar JWT manualmente
                var parts = token.Split('.');
                if (parts.Length != 3)
                {
                    _logger.LogWarning("Token JWT inválido: formato incorrecto");
                    return new List<Claim>();
                }

                // Decodificar el payload (segunda parte)
                var payload = parts[1];

                // Agregar padding si es necesario para Base64
                var paddedPayload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

                // Reemplazar caracteres URL-safe
                paddedPayload = paddedPayload.Replace('-', '+').Replace('_', '/');

                var payloadBytes = Convert.FromBase64String(paddedPayload);
                var payloadJson = System.Text.Encoding.UTF8.GetString(payloadBytes);

                var jwtPayload = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(payloadJson);

                var claims = new List<Claim>();

                foreach (var kvp in jwtPayload)
                {
                    var claimType = kvp.Key;
                    var claimValue = kvp.Value;

                    // Manejar arrays de claims (como roles y permisos)
                    if (claimValue.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in claimValue.EnumerateArray())
                        {
                            if (item.ValueKind == JsonValueKind.String)
                            {
                                claims.Add(new Claim(claimType, item.GetString() ?? ""));
                            }
                        }
                    }
                    else if (claimValue.ValueKind == JsonValueKind.String)
                    {
                        claims.Add(new Claim(claimType, claimValue.GetString() ?? ""));
                    }
                    else if (claimValue.ValueKind == JsonValueKind.Number)
                    {
                        claims.Add(new Claim(claimType, claimValue.GetDecimal().ToString()));
                    }
                    else if (claimValue.ValueKind == JsonValueKind.True || claimValue.ValueKind == JsonValueKind.False)
                    {
                        claims.Add(new Claim(claimType, claimValue.GetBoolean().ToString()));
                    }
                }

                return claims;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error leyendo claims del token");
                return new List<Claim>();
            }
        }

        public bool IsTokenExpired(string token)
        {
            try
            {
                var claims = GetClaimsFromToken(token);
                var expClaim = claims.FirstOrDefault(c => c.Type == "exp");

                if (expClaim == null)
                {
                    _logger.LogWarning("Token JWT no tiene claim de expiración");
                    return true;
                }

                if (long.TryParse(expClaim.Value, out var exp))
                {
                    var expirationTime = DateTimeOffset.FromUnixTimeSeconds(exp);
                    return expirationTime <= DateTimeOffset.UtcNow;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando expiración del token");
                return true;
            }
        }

        #endregion

        #region Authorization Methods

        public async Task<bool> HasPermissionAsync(string permission)
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token) || IsTokenExpired(token))
                    return false;

                var permissions = await GetUserPermissionsAsync();
                return permissions.Contains(permission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando permiso: {Permission}", permission);
                return false;
            }
        }

        public async Task<bool> HasRoleAsync(string role)
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token) || IsTokenExpired(token))
                    return false;

                var roles = await GetUserRolesAsync();
                return roles.Contains(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando rol: {Role}", role);
                return false;
            }
        }

        public async Task<bool> IsSuperAdminAsync()
        {
            return await HasRoleAsync("SUPERADMIN");
        }

        public async Task<bool> IsAdminTenantAsync()
        {
            return await HasRoleAsync("ADMIN_TENANT") || await IsSuperAdminAsync();
        }

        public async Task<List<string>> GetUserPermissionsAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token) || IsTokenExpired(token))
                    return new List<string>();

                var claims = GetClaimsFromToken(token);
                return claims
                    .Where(c => c.Type == "permission")
                    .Select(c => c.Value)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo permisos del usuario");
                return new List<string>();
            }
        }

        public async Task<List<string>> GetUserRolesAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token) || IsTokenExpired(token))
                    return new List<string>();

                var claims = GetClaimsFromToken(token);
                return claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo roles del usuario");
                return new List<string>();
            }
        }

        public async Task<int?> GetCurrentTenantIdAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token) || IsTokenExpired(token))
                    return null;

                var claims = GetClaimsFromToken(token);
                var tenantClaim = claims.FirstOrDefault(c => c.Type == "tenant_id");

                if (tenantClaim != null && int.TryParse(tenantClaim.Value, out int tenantId))
                {
                    return tenantId;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tenant ID del usuario");
                return null;
            }
        }

        #endregion

        #region User and Tenant Info

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                    return false;

                // Validar si el token no ha expirado
                return await IsTokenValidAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task<UsuarioModel?> GetCurrentUserAsync()
        {
            try
            {
                return await _localStorage.GetItemAsync<UsuarioModel>(USER_KEY);
            }
            catch
            {
                return null;
            }
        }

        public async Task<TenantModel?> GetCurrentTenantAsync()
        {
            try
            {
                return await _localStorage.GetItemAsync<TenantModel>(TENANT_KEY);
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region Validation and Initialization

        public async Task<bool> ValidateTokenAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                    return false;

                // Configurar el token en el header si no está configurado
                if (_httpClient.DefaultRequestHeaders.Authorization == null)
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.GetAsync("/api/auth/validar-token");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validando token");
                return false;
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                var token = await GetTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    var isValid = await ValidateTokenAsync();
                    if (isValid)
                    {
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", token);

                        await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(token);
                        AuthenticationStateChanged?.Invoke(true);
                    }
                    else
                    {
                        // Token inválido, limpiar
                        await LogoutAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inicializando AuthService");
            }
        }

        #endregion

        #region Storage Constants (para uso por otras clases)

        public static string TokenKey => TOKEN_KEY;
        public static string UserKey => USER_KEY;
        public static string TenantKey => TENANT_KEY;

        #endregion
    }
}