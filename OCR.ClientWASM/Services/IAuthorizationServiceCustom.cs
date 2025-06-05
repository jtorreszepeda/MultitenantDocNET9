namespace OCR.ClientWASM.Services
{
    public interface IAuthorizationServiceCustom
    {
        Task<bool> HasPermissionAsync(string permission);
        Task<bool> HasRoleAsync(string role);
        Task<bool> IsSuperAdminAsync();
        Task<bool> IsAdminTenantAsync();
        Task<List<string>> GetUserPermissionsAsync();
        Task<List<string>> GetUserRolesAsync();
        Task<int?> GetCurrentTenantIdAsync();
    }
} 