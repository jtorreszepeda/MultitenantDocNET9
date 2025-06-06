using System.Security.Claims;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IAuthService
    {
        // Login/Logout
        Task<bool> LoginAsync(LoginDto loginRequest);
        Task LogoutAsync();

        // Authentication State
        Task<bool> IsAuthenticatedAsync();
        event Action<bool> AuthenticationStateChanged;

        // Token Management
        Task<string?> GetTokenAsync();
        Task<bool> IsTokenValidAsync();
        List<Claim> GetClaimsFromToken(string token);
        bool IsTokenExpired(string token);
        Task<bool> ValidateTokenAsync();

        // Authorization
        Task<bool> HasPermissionAsync(string permission);
        Task<bool> HasRoleAsync(string role);
        Task<bool> IsSuperAdminAsync();
        Task<bool> IsAdminTenantAsync();
        Task<List<string>> GetUserPermissionsAsync();
        Task<List<string>> GetUserRolesAsync();
        Task<int?> GetCurrentTenantIdAsync();

        // User and Tenant Info
        Task<UsuarioModel?> GetCurrentUserAsync();
        Task<TenantModel?> GetCurrentTenantAsync();

        // Initialization
        Task InitializeAsync();
    }
}