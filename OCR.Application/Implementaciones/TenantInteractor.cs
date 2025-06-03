using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class TenantInteractor: ITenantInteractor
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public TenantInteractor(
            ITenantRepository tenantRepository, 
            IUsuarioRepository usuarioRepository,
            IRolRepository rolRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _tenantRepository = tenantRepository;
            _usuarioRepository = usuarioRepository;
            _rolRepository = rolRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateTenant(Tenant tenant)
        {
             _tenantRepository.CreateTenant(tenant);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Tenant> GetTenants()
        {
            return _tenantRepository.GetTenants();
        }

        public IEnumerable<Tenant> GetActiveTenants()
        {
            return _tenantRepository.GetActiveTenants();
        }

        public Tenant GetTenantById(int id)
        {
            return _tenantRepository.GetTenantById(id);
        }

        public Tenant GetTenantByClave(string clave)
        {
            return _tenantRepository.GetTenantByClave(clave);
        }

        public Tenant GetTenantByNombre(string nombre)
        {
            return _tenantRepository.GetTenantByNombre(nombre);
        }

        public async Task UpdateTenant(Tenant tenant)
        {
            _tenantRepository.UpdateTenant(tenant);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTenant(int id)
        {
            _tenantRepository.DeleteTenant(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Usuario> GetUsuariosByTenant(int tenantId)
        {
            return _tenantRepository.GetUsuariosByTenantId(tenantId);
        }

        public async Task<bool> VerificarTenantActivo(int tenantId)
        {
            return await _tenantRepository.VerificarTenantActivo(tenantId);
        }

        public async Task<Tenant> RegistrarTenantConAdmin(string tenantNombre, string tenantClave, string tenantDescripcion,
            string adminNombre, string adminApellido, string adminEmail, string adminPassword)
        {
            // Verificar que no exista un tenant con la misma clave
            var tenantExistente = _tenantRepository.GetTenantByClave(tenantClave);
            if (tenantExistente != null)
            {
                throw new InvalidOperationException($"Ya existe un tenant con la clave '{tenantClave}'");
            }

            // Verificar que no exista un usuario con el mismo email
            var usuarioExistente = await _usuarioRepository.GetUsuarioByEmailAsync(adminEmail);
            if (usuarioExistente != null)
            {
                throw new InvalidOperationException($"Ya existe un usuario con el email '{adminEmail}'");
            }

            // Crear el tenant
            var tenant = new Tenant
            {
                Nombre = tenantNombre,
                Clave = tenantClave,
                Descripcion = tenantDescripcion,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            _tenantRepository.CreateTenant(tenant);
            await _unitOfWork.SaveChangesAsync();

            // Obtener el rol de AdminTenant
            var rolAdminTenant = await _rolRepository.GetRolByClaveAsync("ADMIN_TENANT");
            if (rolAdminTenant == null)
            {
                throw new InvalidOperationException("No se encontró el rol ADMIN_TENANT");
            }

            // Crear el hash de la contraseña
            var (passwordHash, passwordSalt) = _passwordHasher.HashPassword(adminPassword);

            // Crear el usuario administrador
            var adminUsuario = new Usuario
            {
                Email = adminEmail,
                Nombre = adminNombre,
                Apellido = adminApellido,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            await _usuarioRepository.CreateUsuarioAsync(adminUsuario);
            await _unitOfWork.SaveChangesAsync();

            // Asignar el usuario al tenant
            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = adminUsuario.Id,
                TenantId = tenant.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            await _usuarioRepository.AsignarUsuarioATenantAsync(usuarioTenant);

            // Asignar el rol al usuario
            var usuarioRol = new UsuarioRol
            {
                UsuarioId = adminUsuario.Id,
                RolId = rolAdminTenant.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            await _usuarioRepository.AsignarRolAUsuarioAsync(usuarioRol);
            await _unitOfWork.SaveChangesAsync();

            return tenant;
        }
    }
}
