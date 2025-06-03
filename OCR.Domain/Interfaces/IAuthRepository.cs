using OCR.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OCR.Domain.Interfaces
{
    public interface IAuthRepository
    {
        Task<Usuario> ValidarCredenciales(string email, string password);
        Task<List<Rol>> ObtenerRolesUsuario(int usuarioId);
        Task<List<Permiso>> ObtenerPermisosUsuario(int usuarioId);
        Task<bool> VerificarPermisoUsuario(int usuarioId, string clavePermiso);
        Task<List<Tenant>> ObtenerTenantsUsuario(int usuarioId);
        Task<bool> VerificarUsuarioEnTenant(int usuarioId, int tenantId);
    }
} 