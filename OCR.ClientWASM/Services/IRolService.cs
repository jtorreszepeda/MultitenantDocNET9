using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IRolService
    {
        Task<List<RolModel>> GetAllAsync();
        Task<RolModel?> GetByIdAsync(int id);
        Task<RolModel?> GetByClaveAsync(string clave);
        Task<List<RolModel>> GetAvailableRolesAsync();
        Task<RolModel> CreateAsync(RolModel rol);
        Task<RolModel> UpdateAsync(RolModel rol);
        Task<bool> DeleteAsync(int id);
        Task<List<PermisoModel>> GetPermisosRolAsync(int rolId);
        Task<bool> AsignarPermisoAsync(int rolId, int permisoId);
        Task<bool> RemoverPermisoAsync(int rolId, int permisoId);
    }
} 