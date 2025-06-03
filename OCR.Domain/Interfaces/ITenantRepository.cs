using OCR.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OCR.Domain.Interfaces
{
    public interface ITenantRepository
    {
        void CreateTenant(Tenant tenant);
        IEnumerable<Tenant> GetTenants();
        IEnumerable<Tenant> GetActiveTenants();
        Tenant GetTenantById(int id);
        Tenant GetTenantByClave(string clave);
        Tenant GetTenantByNombre(string nombre);
        void UpdateTenant(Tenant tenant);
        void DeleteTenant(int id);
        
        // Métodos para gestión de usuarios por tenant
        IEnumerable<Usuario> GetUsuariosByTenantId(int tenantId);
        Task<bool> VerificarTenantActivo(int tenantId);
    }
}
