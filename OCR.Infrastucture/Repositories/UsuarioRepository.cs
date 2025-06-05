using Microsoft.EntityFrameworkCore;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly OCRContext _context;

        public UsuarioRepository(OCRContext context)
        {
            _context = context;
        }

        public void CreateUsuario(Usuario usuario)
        {
            _context.Set<Usuario>().Add(usuario);
        }

        public async Task CreateUsuarioAsync(Usuario usuario)
        {
            await _context.Set<Usuario>().AddAsync(usuario);
        }

        public Usuario GetUsuarioById(int id)
        {
            return _context.Set<Usuario>()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuarioTenants)
                    .ThenInclude(ut => ut.Tenant)
                .FirstOrDefault(u => u.Id == id);
        }

        public Usuario GetUsuarioByEmail(string email)
        {
            return _context.Set<Usuario>()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuarioTenants)
                    .ThenInclude(ut => ut.Tenant)
                .FirstOrDefault(u => u.Email == email);
        }

        public async Task<Usuario> GetUsuarioByEmailAsync(string email)
        {
            return await _context.Set<Usuario>()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuarioTenants)
                    .ThenInclude(ut => ut.Tenant)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public IEnumerable<Usuario> GetUsuariosByTenantId(int tenantId)
        {
            return _context.Set<Usuario>()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuarioTenants)
                    .ThenInclude(ut => ut.Tenant)
                .Where(u => u.UsuarioTenants.Any(ut => ut.TenantId == tenantId && ut.Activo))
                .ToList();
        }

        public IEnumerable<Usuario> GetAllUsuarios()
        {
            return _context.Set<Usuario>()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuarioTenants)
                    .ThenInclude(ut => ut.Tenant)
                .ToList();
        }

        public void UpdateUsuario(Usuario usuario)
        {
            _context.Set<Usuario>().Update(usuario);
        }

        public void DeleteUsuario(int id)
        {
            var usuario = _context.Set<Usuario>().Find(id);
            if (usuario != null)
            {
                _context.Set<Usuario>().Remove(usuario);
            }
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId)
        {
            var existeRelacion = _context.Set<UsuarioRol>().Any(ur => ur.UsuarioId == usuarioId && ur.RolId == rolId);

            if (!existeRelacion)
            {
                _context.Set<UsuarioRol>().Add(new UsuarioRol
                {
                    UsuarioId = usuarioId,
                    RolId = rolId,
                    FechaAsignacion = DateTime.UtcNow
                });
            }
        }

        public async Task AsignarRolAUsuarioAsync(UsuarioRol usuarioRol)
        {
            var existeRelacion = await _context.Set<UsuarioRol>()
                .AnyAsync(ur => ur.UsuarioId == usuarioRol.UsuarioId && ur.RolId == usuarioRol.RolId);

            if (!existeRelacion)
            {
                await _context.Set<UsuarioRol>().AddAsync(usuarioRol);
            }
        }

        public void RemoverRolDeUsuario(int usuarioId, int rolId)
        {
            var relacion = _context.Set<UsuarioRol>()
                .FirstOrDefault(ur => ur.UsuarioId == usuarioId && ur.RolId == rolId);

            if (relacion != null)
            {
                _context.Set<UsuarioRol>().Remove(relacion);
            }
        }

        public void AsignarTenantAUsuario(int usuarioId, int tenantId)
        {
            var existeRelacion = _context.Set<UsuarioTenant>().Any(ut => ut.UsuarioId == usuarioId && ut.TenantId == tenantId);

            if (!existeRelacion)
            {
                _context.Set<UsuarioTenant>().Add(new UsuarioTenant
                {
                    UsuarioId = usuarioId,
                    TenantId = tenantId,
                    FechaAsignacion = DateTime.UtcNow,
                    Activo = true
                });
            }
        }

        public async Task AsignarUsuarioATenantAsync(UsuarioTenant usuarioTenant)
        {
            var existeRelacion = await _context.Set<UsuarioTenant>()
                .AnyAsync(ut => ut.UsuarioId == usuarioTenant.UsuarioId && ut.TenantId == usuarioTenant.TenantId);

            if (!existeRelacion)
            {
                await _context.Set<UsuarioTenant>().AddAsync(usuarioTenant);
            }
        }

        public void RemoverTenantDeUsuario(int usuarioId, int tenantId)
        {
            var relacion = _context.Set<UsuarioTenant>()
                .FirstOrDefault(ut => ut.UsuarioId == usuarioId && ut.TenantId == tenantId);

            if (relacion != null)
            {
                _context.Set<UsuarioTenant>().Remove(relacion);
            }
        }

        public async Task<bool> VerificarCredenciales(string email, string password)
        {
            // Nota: Este método debe modificarse cuando se implemente el servicio de hash de contraseñas
            // Actualmente solo verifica que exista el usuario con ese email
            return await _context.Set<Usuario>().AnyAsync(u => u.Email == email);
        }

        public async Task<List<Rol>> ObtenerRolesUsuario(int usuarioId)
        {
            return await _context.Set<UsuarioRol>()
                .Where(ur => ur.UsuarioId == usuarioId)
                .Join(_context.Set<Rol>(),
                    ur => ur.RolId,
                    rol => rol.Id,
                    (ur, rol) => rol)
                .ToListAsync();
        }
    }
}