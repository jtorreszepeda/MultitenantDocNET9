using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IRolInteractor
    {
        Task CreateRol(Rol rol);
        IEnumerable<Rol> GetRoles();
        Rol GetRolById(int id);
        Rol GetRolByClave(string clave);
        Task UpdateRol(Rol rol);
        Task DeleteRol(int id);
        
        // Métodos para gestionar permisos
        Task AsignarPermiso(int rolId, int permisoId);
        Task RemoverPermiso(int rolId, int permisoId);
        Task<List<Permiso>> ObtenerPermisosRol(int rolId);
    }
} 