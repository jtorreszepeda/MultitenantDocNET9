using Microsoft.EntityFrameworkCore;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;
using OCR.Infrastucture.Services;
using Microsoft.Extensions.Logging;

namespace OCR.Infrastucture.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly OCRContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<AuthRepository> _logger;

        public AuthRepository(OCRContext context, IPasswordHasher passwordHasher, ILogger<AuthRepository> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<Usuario> ValidarCredenciales(string email, string password)
        {
            _logger.LogInformation("Iniciando validación de credenciales para email: {Email}", email);
            
            // Buscar el usuario por email
            var usuario = await _context.Set<Usuario>()
                .FirstOrDefaultAsync(u => u.Email == email && u.Activo);

            if (usuario == null)
            {
                _logger.LogWarning("Usuario no encontrado o inactivo para email: {Email}", email);
                return null;
            }

            _logger.LogInformation("Usuario encontrado: {UsuarioId}, Email: {Email}", usuario.Id, usuario.Email);
            _logger.LogDebug("Hash almacenado: {Hash}", usuario.PasswordHash);
            _logger.LogDebug("Salt almacenado: {Salt}", usuario.PasswordSalt);

            // Verificar la contraseña usando el hash almacenado
            var esValida = _passwordHasher.VerifyPassword(password, usuario.PasswordHash, usuario.PasswordSalt);
            
            _logger.LogInformation("Resultado de verificación de contraseña: {EsValida}", esValida);
            
            return esValida ? usuario : null;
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

        public async Task<List<Permiso>> ObtenerPermisosUsuario(int usuarioId)
        {
            // Obtener todos los permisos asociados a todos los roles del usuario
            return await _context.Set<UsuarioRol>()
                .Where(ur => ur.UsuarioId == usuarioId)
                .Join(_context.Set<RolPermiso>(),
                    ur => ur.RolId,
                    rp => rp.RolId,
                    (ur, rp) => rp.PermisoId)
                .Join(_context.Set<Permiso>(),
                    permisoId => permisoId,
                    permiso => permiso.Id,
                    (permisoId, permiso) => permiso)
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> VerificarPermisoUsuario(int usuarioId, string clavePermiso)
        {
            // Verificar si el usuario tiene algún rol con el permiso especificado
            var permiso = await _context.Set<Permiso>()
                .FirstOrDefaultAsync(p => p.Clave == clavePermiso);

            if (permiso == null)
                return false;

            return await _context.Set<UsuarioRol>()
                .Where(ur => ur.UsuarioId == usuarioId)
                .Join(_context.Set<RolPermiso>(),
                    ur => ur.RolId,
                    rp => rp.RolId,
                    (ur, rp) => rp.PermisoId)
                .AnyAsync(permisoId => permisoId == permiso.Id);
        }

        public async Task<List<Tenant>> ObtenerTenantsUsuario(int usuarioId)
        {
            return await _context.Set<UsuarioTenant>()
                .Where(ut => ut.UsuarioId == usuarioId && ut.Activo)
                .Join(_context.Set<Tenant>(),
                    ut => ut.TenantId,
                    tenant => tenant.Id,
                    (ut, tenant) => tenant)
                .ToListAsync();
        }

        public async Task<bool> VerificarUsuarioEnTenant(int usuarioId, int tenantId)
        {
            return await _context.Set<UsuarioTenant>()
                .AnyAsync(ut => ut.UsuarioId == usuarioId && ut.TenantId == tenantId && ut.Activo);
        }
    }
}