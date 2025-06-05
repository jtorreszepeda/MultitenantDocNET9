using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IUsuarioInteractor
    {
        Task CreateUsuario(Usuario usuario);
        Usuario GetUsuarioById(int id);
        Usuario GetUsuarioByEmail(string email);
        IEnumerable<Usuario> GetUsuariosByTenant(int tenantId);
        IEnumerable<Usuario> GetAllUsuarios();
        Task UpdateUsuario(Usuario usuario);
        Task DeleteUsuario(int id);
        
        // Métodos de gestión de relaciones
        Task AsignarRol(int usuarioId, int rolId);
        Task RemoverRol(int usuarioId, int rolId);
        Task AsignarTenant(int usuarioId, int tenantId);
        Task RemoverTenant(int usuarioId, int tenantId);
        
        // Métodos relacionados con roles
        Task<List<Rol>> ObtenerRolesUsuario(int usuarioId);

        // Método para crear usuario con roles y tenant automático para la aplicación multitenant
        Task<Usuario> CreateUsuarioConRolesYTenant(Usuario usuario, List<int> roleIds, int? tenantId = null);
    }
} 