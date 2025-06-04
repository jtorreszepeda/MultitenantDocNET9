using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IUsuarioService
    {
        Task<List<UsuarioModel>> GetAllAsync();
        Task<UsuarioModel?> GetByIdAsync(int id);
        Task<UsuarioModel> CreateAsync(UsuarioModel usuario);
        Task<UsuarioModel> UpdateAsync(int id, UsuarioModel usuario);
        Task<bool> DeleteAsync(int id);
        Task<List<UsuarioModel>> GetByTenantAsync(int tenantId);
        Task<bool> AssignRoleAsync(int usuarioId, string roleName);
        Task<bool> RemoveRoleAsync(int usuarioId, string roleName);
        
        // Nuevos métodos para gestión de roles
        Task<List<RolModel>> GetAvailableRolesAsync();
        Task<List<RolModel>> GetUserRolesAsync(int usuarioId);
        Task<bool> AssignRoleToUserAsync(int usuarioId, int rolId);
        Task<bool> RemoveRoleFromUserAsync(int usuarioId, int rolId);
    }
}