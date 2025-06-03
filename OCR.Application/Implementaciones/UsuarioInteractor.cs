using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class UsuarioInteractor : IUsuarioInteractor
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UsuarioInteractor(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
        {
            _usuarioRepository = usuarioRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateUsuario(Usuario usuario)
        {
            _usuarioRepository.CreateUsuario(usuario);
            await _unitOfWork.SaveChangesAsync();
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
    }
} 