using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IUsuarioInteractor
    {
        Task CreateUsuario(Usuario usuario);
        Usuario GetUsuarioById(int id);
        Usuario GetUsuarioByEmail(string email);
        IEnumerable<Usuario> GetUsuariosByTenant(int tenantId);
        Task UpdateUsuario(Usuario usuario);
        Task DeleteUsuario(int id);
        
        // Métodos de gestión de relaciones
        Task AsignarRol(int usuarioId, int rolId);
        Task RemoverRol(int usuarioId, int rolId);
        Task AsignarTenant(int usuarioId, int tenantId);
        Task RemoverTenant(int usuarioId, int tenantId);
        
        // Métodos relacionados con roles
        Task<List<Rol>> ObtenerRolesUsuario(int usuarioId);
    }
} 