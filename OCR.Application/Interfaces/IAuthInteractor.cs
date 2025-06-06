using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IAuthInteractor
    {
        Task<Usuario> Login(string email, string password);
        Task<bool> ValidarToken(int usuarioId, int tenantId);
        Task<List<Rol>> ObtenerRolesUsuario(int usuarioId);
        Task<List<Permiso>> ObtenerPermisosUsuario(int usuarioId);
        Task<List<Tenant>> ObtenerTenantsUsuario(int usuarioId);
        Task<bool> VerificarPermisoUsuario(int usuarioId, string clavePermiso);
        Task<bool> VerificarUsuarioEnTenant(int usuarioId, int tenantId);

        string ValidarUsuario(int? usuarioId, string permiso);
    }
}