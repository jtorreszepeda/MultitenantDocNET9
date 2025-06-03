using OCR.Domain.Entities;
using System.Collections.Generic;

namespace OCR.Domain.Interfaces
{
    public interface IPermisoRepository
    {
        void CreatePermiso(Permiso permiso);
        IEnumerable<Permiso> GetPermisos();
        Permiso GetPermisoById(int id);
        Permiso GetPermisoByClave(string clave);
        void UpdatePermiso(Permiso permiso);
        void DeletePermiso(int id);
        
        // Métodos para consultas específicas
        IEnumerable<Permiso> GetPermisosByRolId(int rolId);
    }
} 