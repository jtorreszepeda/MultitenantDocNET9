using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class RolInteractor : IRolInteractor
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RolInteractor(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateRol(Rol rol)
        {
            _rolRepository.CreateRol(rol);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Rol> GetRoles()
        {
            return _rolRepository.GetRoles();
        }

        public Rol GetRolById(int id)
        {
            return _rolRepository.GetRolById(id);
        }

        public Rol GetRolByClave(string clave)
        {
            return _rolRepository.GetRolByClave(clave);
        }

        public async Task UpdateRol(Rol rol)
        {
            rol.FechaModificacion = DateTime.UtcNow;
            _rolRepository.UpdateRol(rol);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRol(int id)
        {
            _rolRepository.DeleteRol(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AsignarPermiso(int rolId, int permisoId)
        {
            _rolRepository.AsignarPermisoARol(rolId, permisoId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoverPermiso(int rolId, int permisoId)
        {
            _rolRepository.RemoverPermisoDeRol(rolId, permisoId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Permiso>> ObtenerPermisosRol(int rolId)
        {
            return await _rolRepository.ObtenerPermisosRol(rolId);
        }
    }
} 