using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface ITenantInteractor
    {
        Task CreateTenant(Tenant tenant);
        IEnumerable<Tenant> GetTenants();
        IEnumerable<Tenant> GetActiveTenants();
        Tenant GetTenantById(int id);
        Tenant GetTenantByClave(string clave);
        Tenant GetTenantByNombre(string nombre);
        Task UpdateTenant(Tenant tenant);
        Task DeleteTenant(int id);
        
        // Métodos para gestión de usuarios por tenant
        IEnumerable<Usuario> GetUsuariosByTenant(int tenantId);
        Task<bool> VerificarTenantActivo(int tenantId);
        
        // Método para registro de tenant con administrador
        Task<Tenant> RegistrarTenantConAdmin(string tenantNombre, string tenantClave, string tenantDescripcion,
            string adminNombre, string adminApellido, string adminEmail, string adminPassword);
    }
}