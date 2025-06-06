using Microsoft.EntityFrameworkCore;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly OCRContext _context;

        public RolRepository(OCRContext context)
        {
            _context = context;
        }

        public void CreateRol(Rol rol)
        {
            _context.Set<Rol>().Add(rol);
        }

        public IEnumerable<Rol> GetRoles()
        {
            return _context.Set<Rol>().ToList();
        }

        public Rol GetRolById(int id)
        {
            return _context.Set<Rol>().Find(id);
        }

        public Rol GetRolByClave(string clave)
        {
            return _context.Set<Rol>().FirstOrDefault(r => r.Clave == clave);
        }

        public async Task<Rol> GetRolByClaveAsync(string clave)
        {
            return await _context.Set<Rol>().FirstOrDefaultAsync(r => r.Clave == clave);
        }

        public void UpdateRol(Rol rol)
        {
            _context.Set<Rol>().Update(rol);
        }

        public void DeleteRol(int id)
        {
            var rol = _context.Set<Rol>().Find(id);
            if (rol != null)
            {
                _context.Set<Rol>().Remove(rol);
            }
        }

        public void AsignarPermisoARol(int rolId, int permisoId)
        {
            var existeRelacion = _context.Set<RolPermiso>().Any(rp => rp.RolId == rolId && rp.PermisoId == permisoId);

            if (!existeRelacion)
            {
                _context.Set<RolPermiso>().Add(new RolPermiso
                {
                    RolId = rolId,
                    PermisoId = permisoId
                });
            }
        }

        public void RemoverPermisoDeRol(int rolId, int permisoId)
        {
            var relacion = _context.Set<RolPermiso>()
                .FirstOrDefault(rp => rp.RolId == rolId && rp.PermisoId == permisoId);

            if (relacion != null)
            {
                _context.Set<RolPermiso>().Remove(relacion);
            }
        }

        public async Task<List<Permiso>> ObtenerPermisosRol(int rolId)
        {
            return await _context.Set<RolPermiso>()
                .Where(rp => rp.RolId == rolId)
                .Join(_context.Set<Permiso>(),
                    rp => rp.PermisoId,
                    permiso => permiso.Id,
                    (rp, permiso) => permiso)
                .ToListAsync();
        }

        // Nuevos métodos para obtener roles con permisos incluidos
        public IEnumerable<Rol> GetRolesConPermisos()
        {
            return _context.Set<Rol>()
                .Include(r => r.RolPermisos)
                    .ThenInclude(rp => rp.Permiso)
                .ToList();
        }

        public Rol GetRolByIdConPermisos(int id)
        {
            return _context.Set<Rol>()
                .Include(r => r.RolPermisos)
                    .ThenInclude(rp => rp.Permiso)
                .FirstOrDefault(r => r.Id == id);
        }

        public Rol GetRolByClaveConPermisos(string clave)
        {
            return _context.Set<Rol>()
                .Include(r => r.RolPermisos)
                    .ThenInclude(rp => rp.Permiso)
                .FirstOrDefault(r => r.Clave == clave);
        }
    }
}