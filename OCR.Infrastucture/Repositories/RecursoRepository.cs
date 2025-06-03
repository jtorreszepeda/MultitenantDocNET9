using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;

namespace OCR.Infrastucture.Repositories
{
    public class RecursoRepository: IRecursoRepository
    {
        private readonly OCRContext _context;
        
        public RecursoRepository(OCRContext context) => _context = context;

        public void CreateRecurso(Recurso recurso)
        {
            _context.Recursos.Add(recurso);
        }

        public IEnumerable<Recurso> GetRecursos()
        {
            return _context.Recursos;
        }

        public Recurso? GetRecursoById(int id)
        {
            return _context.Recursos.Find(id);
        }

        public void UpdateRecurso(Recurso recurso)
        {
            _context.Recursos.Update(recurso);
        }

        public void DeleteRecurso(int id)
        {
            var recurso = _context.Recursos.Find(id);
            if (recurso != null)
            {
                _context.Recursos.Remove(recurso);
            }
        }
    }
}
