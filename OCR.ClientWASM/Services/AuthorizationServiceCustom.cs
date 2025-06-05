using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace OCR.ClientWASM.Services
{
    public class AuthorizationServiceCustom : IAuthorizationServiceCustom
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public AuthorizationServiceCustom(AuthenticationStateProvider authenticationStateProvider)
        {
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<bool> HasPermissionAsync(string permission)
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated != true)
                return false;

            var permissions = await GetUserPermissionsAsync();
            return permissions.Contains(permission);
        }

        public async Task<bool> HasRoleAsync(string role)
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated != true)
                return false;

            return authState.User.IsInRole(role);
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
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated != true)
                return new List<string>();

            // Los permisos están almacenados como claims individuales con tipo "permission"
            return authState.User.Claims
                .Where(c => c.Type == "permission")
                .Select(c => c.Value)
                .ToList();
        }

        public async Task<List<string>> GetUserRolesAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated != true)
                return new List<string>();

            return authState.User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();
        }

        public async Task<int?> GetCurrentTenantIdAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated != true)
                return null;

            var tenantClaim = authState.User.FindFirst("tenant_id");
            if (tenantClaim != null && int.TryParse(tenantClaim.Value, out int tenantId))
            {
                return tenantId;
            }

            return null;
        }
    }
} 