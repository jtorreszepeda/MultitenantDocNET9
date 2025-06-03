using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(LoginDto loginRequest);
        Task LogoutAsync();
        Task<bool> IsAuthenticatedAsync();
        Task<string?> GetTokenAsync();
        Task<UsuarioModel?> GetCurrentUserAsync();
        Task<TenantModel?> GetCurrentTenantAsync();
        Task<bool> ValidateTokenAsync();
        Task InitializeAsync();
        event Action<bool> AuthenticationStateChanged;
    }
}