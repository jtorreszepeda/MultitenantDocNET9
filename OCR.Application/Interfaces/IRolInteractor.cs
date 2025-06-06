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
        
        // Método para actualizar rol con permisos
        Task UpdateRolConPermisos(Rol rol, List<int> permisosIds);
        
        // Métodos para obtener roles con permisos incluidos
        IEnumerable<Rol> GetRolesConPermisos();
        Rol GetRolByIdConPermisos(int id);
        Rol GetRolByClaveConPermisos(string clave);
    }
} 