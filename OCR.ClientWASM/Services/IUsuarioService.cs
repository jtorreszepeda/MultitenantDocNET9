using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IUsuarioService
    {
        Task<List<UsuarioModel>> GetAllAsync();
        Task<UsuarioModel?> GetByIdAsync(int id);
        Task<UsuarioModel> CreateAsync(UsuarioRegistroModel usuario);
        Task<UsuarioModel> UpdateAsync(int id, UsuarioModel usuario);
        Task<bool> DeleteAsync(int id);
        Task<List<UsuarioModel>> GetByTenantAsync(int tenantId);
        Task<bool> AssignRoleAsync(int usuarioId, string roleName);
        Task<bool> RemoveRoleAsync(int usuarioId, string roleName);
    }
}