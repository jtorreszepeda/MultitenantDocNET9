using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IPermisoInteractor
    {
        Task CreatePermiso(Permiso permiso);
        IEnumerable<Permiso> GetPermisos();
        Permiso GetPermisoById(int id);
        Permiso GetPermisoByClave(string clave);
        Task UpdatePermiso(Permiso permiso);
        Task DeletePermiso(int id);
        
        // Métodos para consultas específicas
        IEnumerable<Permiso> GetPermisosByRol(int rolId);
    }
} 