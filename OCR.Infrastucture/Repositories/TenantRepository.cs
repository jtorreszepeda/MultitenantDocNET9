using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly OCRContext _context;

        public TenantRepository(OCRContext context)
        {
            _context = context;
        }

        public void CreateTenant(Tenant tenant)
        {
            _context.Tenants.Add(tenant);
        }

        public IEnumerable<Tenant> GetTenants()
        {
            return _context.Tenants.ToList();
        }

        public IEnumerable<Tenant> GetActiveTenants()
        {
            return _context.Tenants.Where(t => t.Activo).ToList();
        }

        public Tenant GetTenantById(int id)
        {
            return _context.Tenants.Find(id);
        }

        public Tenant GetTenantByClave(string clave)
        {
            return _context.Tenants.FirstOrDefault(t => t.Clave == clave);
        }

        public Tenant GetTenantByNombre(string nombre)
        {
            return _context.Tenants.FirstOrDefault(t => t.Nombre == nombre);
        }

        public void UpdateTenant(Tenant tenant)
        {
            _context.Tenants.Update(tenant);
        }

        public void DeleteTenant(int id)
        {
            var tenant = _context.Tenants.Find(id);
            if (tenant != null)
            {
                _context.Tenants.Remove(tenant);
            }
        }

        public IEnumerable<Usuario> GetUsuariosByTenantId(int tenantId)
        {
            return _context.Set<UsuarioTenant>()
                .Where(ut => ut.TenantId == tenantId && ut.Activo)
                .Join(_context.Set<Usuario>(),
                    ut => ut.UsuarioId,
                    usuario => usuario.Id,
                    (ut, usuario) => usuario)
                .ToList();
        }

        public async Task<bool> VerificarTenantActivo(int tenantId)
        {
            var tenant = await _context.Tenants.FindAsync(tenantId);
            return tenant != null && tenant.Activo;
        }
    }
}
