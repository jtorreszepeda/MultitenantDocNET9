using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IPermisoService
    {
        Task<List<PermisoModel>> GetAllAsync();
        Task<PermisoModel?> GetByIdAsync(int id);
        Task<PermisoModel?> GetByClaveAsync(string clave);
        Task<PermisoModel> CreateAsync(PermisoModel permiso);
        Task<PermisoModel> UpdateAsync(PermisoModel permiso);
        Task<bool> DeleteAsync(int id);
        Task<List<PermisoModel>> GetPermisosByRolAsync(int rolId);
    }
} 