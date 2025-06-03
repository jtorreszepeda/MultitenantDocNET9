using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.Application
{
    public class PermisoInteractor : IPermisoInteractor
    {
        private readonly IPermisoRepository _permisoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PermisoInteractor(IPermisoRepository permisoRepository, IUnitOfWork unitOfWork)
        {
            _permisoRepository = permisoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreatePermiso(Permiso permiso)
        {
            _permisoRepository.CreatePermiso(permiso);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Permiso> GetPermisos()
        {
            return _permisoRepository.GetPermisos();
        }

        public Permiso GetPermisoById(int id)
        {
            return _permisoRepository.GetPermisoById(id);
        }

        public Permiso GetPermisoByClave(string clave)
        {
            return _permisoRepository.GetPermisoByClave(clave);
        }

        public async Task UpdatePermiso(Permiso permiso)
        {
            permiso.FechaModificacion = DateTime.UtcNow;
            _permisoRepository.UpdatePermiso(permiso);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeletePermiso(int id)
        {
            _permisoRepository.DeletePermiso(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Permiso> GetPermisosByRol(int rolId)
        {
            return _permisoRepository.GetPermisosByRolId(rolId);
        }
    }
} 