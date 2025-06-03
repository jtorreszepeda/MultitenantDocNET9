using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class AuthInteractor : IAuthInteractor
    {
        private readonly IAuthRepository _authRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthInteractor(IAuthRepository authRepository, IUnitOfWork unitOfWork)
        {
            _authRepository = authRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Usuario> Login(string email, string password)
        {
            return await _authRepository.ValidarCredenciales(email, password);
        }

        public async Task<bool> ValidarToken(int usuarioId, int tenantId)
        {
            return await _authRepository.VerificarUsuarioEnTenant(usuarioId, tenantId);
        }

        public async Task<List<Rol>> ObtenerRolesUsuario(int usuarioId)
        {
            return await _authRepository.ObtenerRolesUsuario(usuarioId);
        }

        public async Task<List<Permiso>> ObtenerPermisosUsuario(int usuarioId)
        {
            return await _authRepository.ObtenerPermisosUsuario(usuarioId);
        }

        public async Task<List<Tenant>> ObtenerTenantsUsuario(int usuarioId)
        {
            return await _authRepository.ObtenerTenantsUsuario(usuarioId);
        }

        public async Task<bool> VerificarPermisoUsuario(int usuarioId, string clavePermiso)
        {
            return await _authRepository.VerificarPermisoUsuario(usuarioId, clavePermiso);
        }

        public async Task<bool> VerificarUsuarioEnTenant(int usuarioId, int tenantId)
        {
            return await _authRepository.VerificarUsuarioEnTenant(usuarioId, tenantId);
        }
    }
} 