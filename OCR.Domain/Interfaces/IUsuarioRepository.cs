using OCR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OCR.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        void CreateUsuario(Usuario usuario);
        Task CreateUsuarioAsync(Usuario usuario);
        Usuario GetUsuarioById(int id);
        Usuario GetUsuarioByEmail(string email);
        Task<Usuario> GetUsuarioByEmailAsync(string email);
        IEnumerable<Usuario> GetUsuariosByTenantId(int tenantId);
        IEnumerable<Usuario> GetAllUsuarios();
        void UpdateUsuario(Usuario usuario);
        void DeleteUsuario(int id);
        
        // Métodos de gestión de relaciones
        void AsignarRolAUsuario(int usuarioId, int rolId);
        Task AsignarRolAUsuarioAsync(UsuarioRol usuarioRol);
        void RemoverRolDeUsuario(int usuarioId, int rolId);
        void AsignarTenantAUsuario(int usuarioId, int tenantId);
        Task AsignarUsuarioATenantAsync(UsuarioTenant usuarioTenant);
        void RemoverTenantDeUsuario(int usuarioId, int tenantId);
        
        // Métodos relacionados con la autenticación
        Task<bool> VerificarCredenciales(string email, string password);
        Task<List<Rol>> ObtenerRolesUsuario(int usuarioId);
    }
} 