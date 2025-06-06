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

        public async Task UpdateRolConPermisos(Rol rol, List<int> permisosIds)
        {
            // Actualizar el rol básico
            rol.FechaModificacion = DateTime.UtcNow;
            _rolRepository.UpdateRol(rol);

            // Obtener permisos actuales del rol
            var permisosActuales = await _rolRepository.ObtenerPermisosRol(rol.Id);
            var permisosActualesIds = permisosActuales.Select(p => p.Id).ToList();

            // Determinar permisos a agregar y a remover
            var permisosAAgregar = permisosIds.Except(permisosActualesIds).ToList();
            var permisosARemover = permisosActualesIds.Except(permisosIds).ToList();

            // Agregar nuevos permisos
            foreach (var permisoId in permisosAAgregar)
            {
                _rolRepository.AsignarPermisoARol(rol.Id, permisoId);
            }

            // Remover permisos que ya no están asignados
            foreach (var permisoId in permisosARemover)
            {
                _rolRepository.RemoverPermisoDeRol(rol.Id, permisoId);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // Métodos para obtener roles con permisos incluidos
        public IEnumerable<Rol> GetRolesConPermisos()
        {
            return _rolRepository.GetRolesConPermisos();
        }

        public Rol GetRolByIdConPermisos(int id)
        {
            return _rolRepository.GetRolByIdConPermisos(id);
        }

        public Rol GetRolByClaveConPermisos(string clave)
        {
            return _rolRepository.GetRolByClaveConPermisos(clave);
        }
    }
} 