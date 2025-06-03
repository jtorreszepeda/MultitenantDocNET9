using System.Net.Http.Headers;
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

                        // Guardar el token
                        await _localStorage.SetItemAsync(TOKEN_KEY, loginResponse.Token);
                        await _localStorage.SetItemAsync(USER_KEY, usuarioModel);
                        await _localStorage.SetItemAsync(TENANT_KEY, tenantModel);

                        // Configurar el HttpClient con el token
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", loginResponse.Token);

                        // Notificar cambio de estado de autenticación
                        await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(usuarioModel);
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

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);
                if (string.IsNullOrEmpty(token))
                    return false;

                // Validar si el token no ha expirado
                return await ValidateTokenAsync();
            }
            catch
            {
                return false;
            }
        }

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

                        var user = await GetCurrentUserAsync();
                        if (user != null)
                        {
                            await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(user);
                            AuthenticationStateChanged?.Invoke(true);
                        }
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
    }
}