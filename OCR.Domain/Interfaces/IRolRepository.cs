using OCR.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OCR.Domain.Interfaces
{
    public interface IRolRepository
    {
        void CreateRol(Rol rol);
        IEnumerable<Rol> GetRoles();
        Rol GetRolById(int id);
        Rol GetRolByClave(string clave);
        Task<Rol> GetRolByClaveAsync(string clave);
        void UpdateRol(Rol rol);
        void DeleteRol(int id);
        
        // Métodos para gestionar relaciones con permisos
        void AsignarPermisoARol(int rolId, int permisoId);
        void RemoverPermisoDeRol(int rolId, int permisoId);
        Task<List<Permiso>> ObtenerPermisosRol(int rolId);
        
        // Métodos para obtener roles con permisos incluidos
        IEnumerable<Rol> GetRolesConPermisos();
        Rol GetRolByIdConPermisos(int id);
        Rol GetRolByClaveConPermisos(string clave);
    }
} 