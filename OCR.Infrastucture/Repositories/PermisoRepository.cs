using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class PermisoRepository : IPermisoRepository
    {
        private readonly OCRContext _context;

        public PermisoRepository(OCRContext context)
        {
            _context = context;
        }

        public void CreatePermiso(Permiso permiso)
        {
            _context.Set<Permiso>().Add(permiso);
        }

        public IEnumerable<Permiso> GetPermisos()
        {
            return _context.Set<Permiso>().ToList();
        }

        public Permiso GetPermisoById(int id)
        {
            return _context.Set<Permiso>().Find(id);
        }

        public Permiso GetPermisoByClave(string clave)
        {
            return _context.Set<Permiso>().FirstOrDefault(p => p.Clave == clave);
        }

        public void UpdatePermiso(Permiso permiso)
        {
            _context.Set<Permiso>().Update(permiso);
        }

        public void DeletePermiso(int id)
        {
            var permiso = _context.Set<Permiso>().Find(id);
            if (permiso != null)
            {
                _context.Set<Permiso>().Remove(permiso);
            }
        }

        public IEnumerable<Permiso> GetPermisosByRolId(int rolId)
        {
            return _context.Set<RolPermiso>()
                .Where(rp => rp.RolId == rolId)
                .Join(_context.Set<Permiso>(),
                    rp => rp.PermisoId,
                    permiso => permiso.Id,
                    (rp, permiso) => permiso)
                .ToList();
        }
    }
}