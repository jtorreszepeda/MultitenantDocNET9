using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private readonly ILogger<CustomAuthStateProvider> _logger;

        private const string TOKEN_KEY = "authToken";
        private const string USER_KEY = "currentUser";

        public CustomAuthStateProvider(ILocalStorageService localStorage, ILogger<CustomAuthStateProvider> logger)
        {
            _localStorage = localStorage;
            _logger = logger;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);
                var user = await _localStorage.GetItemAsync<UsuarioModel>(USER_KEY);

                if (string.IsNullOrEmpty(token) || user == null)
                {
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                // Verificar si el token no ha expirado (básico)
                if (IsTokenExpired(token))
                {
                    await ClearStorageAsync();
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Nombre), new Claim(ClaimTypes.Email, user.Email), new Claim("tenant", user.TenantNombre) };                // Agregar roles si existen en el usuario                if (user.Roles != null && user.Roles.Count > 0)                {                    foreach (var rol in user.Roles)                    {                        claims.Add(new Claim(ClaimTypes.Role, rol));                    }                }

                var identity = new ClaimsIdentity(claims, "jwt");
                var principal = new ClaimsPrincipal(identity);

                return new AuthenticationState(principal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo estado de autenticación");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        public async Task MarkUserAsAuthenticated(UsuarioModel user)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Nombre), new Claim(ClaimTypes.Email, user.Email), new Claim("tenant", user.TenantNombre) }; if (user.Roles != null && user.Roles.Count > 0) { foreach (var rol in user.Roles) { claims.Add(new Claim(ClaimTypes.Role, rol.Value)); } }

            var identity = new ClaimsIdentity(claims, "jwt");
            var principal = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await ClearStorageAsync();
            var identity = new ClaimsIdentity();
            var principal = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
        }

        private async Task ClearStorageAsync()
        {
            try
            {
                await _localStorage.RemoveItemAsync(TOKEN_KEY);
                await _localStorage.RemoveItemAsync(USER_KEY);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error limpiando storage");
            }
        }

        private bool IsTokenExpired(string token)
        {
            try
            {
                // Decodificar básico del JWT para verificar expiración
                var parts = token.Split('.');
                if (parts.Length != 3)
                    return true;

                var payload = parts[1];
                // Agregar padding si es necesario
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }

                var payloadBytes = Convert.FromBase64String(payload);
                var payloadJson = System.Text.Encoding.UTF8.GetString(payloadBytes);
                var payloadData = JsonSerializer.Deserialize<Dictionary<string, object>>(payloadJson);

                if (payloadData != null && payloadData.TryGetValue("exp", out var expValue))
                {
                    if (long.TryParse(expValue.ToString(), out var exp))
                    {
                        var expiration = DateTimeOffset.FromUnixTimeSeconds(exp);
                        return DateTimeOffset.UtcNow >= expiration;
                    }
                }

                return true; // Si no se puede determinar, considerar expirado
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando expiración del token");
                return true;
            }
        }
    }
}