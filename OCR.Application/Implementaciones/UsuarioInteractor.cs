using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class UsuarioInteractor : IUsuarioInteractor
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITenantRepository _tenantRepository;
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UsuarioInteractor(
            IUsuarioRepository usuarioRepository, 
            ITenantRepository tenantRepository,
            IRolRepository rolRepository,
            IUnitOfWork unitOfWork)
        {
            _usuarioRepository = usuarioRepository;
            _tenantRepository = tenantRepository;
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Usuario> CreateUsuario(Usuario usuario)
        {
            _usuarioRepository.CreateUsuario(usuario);
            await _unitOfWork.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> CreateUsuarioConRolesYTenant(Usuario usuario, List<int> roleIds, int? tenantId = null)
        {
            // Validar que el email no exista
            var usuarioExistente = await _usuarioRepository.GetUsuarioByEmailAsync(usuario.Email);
            if (usuarioExistente != null)
            {
                throw new InvalidOperationException($"Ya existe un usuario con el email '{usuario.Email}'");
            }

            // Crear el usuario
            await _usuarioRepository.CreateUsuarioAsync(usuario);
            await _unitOfWork.SaveChangesAsync();

            // Asignar roles
            if (roleIds != null && roleIds.Any())
            {
                // Usar roles especificados
                foreach (var rolId in roleIds)
                {
                    var rol = _rolRepository.GetRolById(rolId);
                    if (rol != null)
                    {
                        var usuarioRol = new UsuarioRol
                        {
                            UsuarioId = usuario.Id,
                            RolId = rolId,
                            FechaAsignacion = DateTime.UtcNow
                        };
                        await _usuarioRepository.AsignarRolAUsuarioAsync(usuarioRol);
                    }
                }
            }
            else
            {
                // Si no se especificaron roles, asignar rol por defecto
                var rolPorDefecto = await _rolRepository.GetRolByClaveAsync("USUARIO_OPERADOR");
                if (rolPorDefecto != null)
                {
                    var usuarioRol = new UsuarioRol
                    {
                        UsuarioId = usuario.Id,
                        RolId = rolPorDefecto.Id,
                        FechaAsignacion = DateTime.UtcNow
                    };
                    await _usuarioRepository.AsignarRolAUsuarioAsync(usuarioRol);
                }
            }

            // Asignar tenant si se proporcionó
            if (tenantId.HasValue)
            {
                // Verificar que el tenant existe y está activo
                var tenantActivo = await _tenantRepository.VerificarTenantActivo(tenantId.Value);
                if (tenantActivo)
                {
                    var usuarioTenant = new UsuarioTenant
                    {
                        UsuarioId = usuario.Id,
                        TenantId = tenantId.Value,
                        FechaAsignacion = DateTime.UtcNow,
                        Activo = true
                    };
                    await _usuarioRepository.AsignarUsuarioATenantAsync(usuarioTenant);
                }
                else
                {
                    throw new InvalidOperationException($"El tenant con ID {tenantId} no existe o no está activo");
                }
            }
            else
            {
                // Si no se especifica tenant, intentar usar el tenant "SISTEMA" como fallback
                // solo para SuperAdmins o cuando no hay contexto de tenant
                var tenantSistema = _tenantRepository.GetTenantByClave("SISTEMA");
                if (tenantSistema != null)
                {
                    var usuarioTenant = new UsuarioTenant
                    {
                        UsuarioId = usuario.Id,
                        TenantId = tenantSistema.Id,
                        FechaAsignacion = DateTime.UtcNow,
                        Activo = true
                    };
                    await _usuarioRepository.AsignarUsuarioATenantAsync(usuarioTenant);
                }
            }

            // Guardar todas las relaciones
            await _unitOfWork.SaveChangesAsync();

            return usuario;
        }

        public Usuario GetUsuarioById(int id)
        {
            return _usuarioRepository.GetUsuarioById(id);
        }

        public Usuario GetUsuarioByEmail(string email)
        {
            return _usuarioRepository.GetUsuarioByEmail(email);
        }

        public IEnumerable<Usuario> GetUsuariosByTenant(int tenantId)
        {
            return _usuarioRepository.GetUsuariosByTenantId(tenantId);
        }

        public IEnumerable<Usuario> GetAllUsuarios()
        {
            return _usuarioRepository.GetAllUsuarios();
        }

        public async Task UpdateUsuario(Usuario usuario)
        {
            usuario.FechaModificacion = DateTime.UtcNow;
            _usuarioRepository.UpdateUsuario(usuario);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteUsuario(int id)
        {
            _usuarioRepository.DeleteUsuario(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AsignarRol(int usuarioId, int rolId)
        {
            _usuarioRepository.AsignarRolAUsuario(usuarioId, rolId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoverRol(int usuarioId, int rolId)
        {
            _usuarioRepository.RemoverRolDeUsuario(usuarioId, rolId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AsignarTenant(int usuarioId, int tenantId)
        {
            _usuarioRepository.AsignarTenantAUsuario(usuarioId, tenantId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoverTenant(int usuarioId, int tenantId)
        {
            _usuarioRepository.RemoverTenantDeUsuario(usuarioId, tenantId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Rol>> ObtenerRolesUsuario(int usuarioId)
        {
            return await _usuarioRepository.ObtenerRolesUsuario(usuarioId);
        }

        public async Task UpdateUsuarioConRoles(Usuario usuario, List<int> rolesIds)
        {
            // Actualizar el usuario básico
            usuario.FechaModificacion = DateTime.UtcNow;
            _usuarioRepository.UpdateUsuario(usuario);

            // Obtener roles actuales del usuario
            var rolesActuales = await _usuarioRepository.ObtenerRolesUsuario(usuario.Id);
            var rolesActualesIds = rolesActuales.Select(r => r.Id).ToList();

            // Determinar roles a agregar y a remover
            var rolesAAgregar = rolesIds.Except(rolesActualesIds).ToList();
            var rolesARemover = rolesActualesIds.Except(rolesIds).ToList();

            // Agregar nuevos roles
            foreach (var rolId in rolesAAgregar)
            {
                _usuarioRepository.AsignarRolAUsuario(usuario.Id, rolId);
            }

            // Remover roles que ya no están asignados
            foreach (var rolId in rolesARemover)
            {
                _usuarioRepository.RemoverRolDeUsuario(usuario.Id, rolId);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
} 