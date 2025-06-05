using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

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

                if (string.IsNullOrEmpty(token))
                {
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                // Verificar si el token no ha expirado (básico)
                if (IsTokenExpired(token))
                {
                    await ClearStorageAsync();
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                // Leer los claims directamente del token JWT
                var claims = GetClaimsFromToken(token);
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

        public async Task MarkUserAsAuthenticated(string token)
        {
            // Leer los claims directamente del token JWT
            var claims = GetClaimsFromToken(token);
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

        private List<Claim> GetClaimsFromToken(string token)
        {
            try
            {
                // Decodificar JWT manualmente sin usar System.IdentityModel.Tokens.Jwt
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

        private bool IsTokenExpired(string token)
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
    }
}