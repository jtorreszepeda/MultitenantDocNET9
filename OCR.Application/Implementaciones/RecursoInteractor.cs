using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Application.Interfaces;

namespace OCR.Application
{
    public class RecursoInteractor: IRecursoInteractor
    {
        private readonly IRecursoRepository _recursoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RecursoInteractor(IRecursoRepository recursoRepository, IUnitOfWork unitOfWork)
        {
            _recursoRepository = recursoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateRecurso(Recurso recurso)
        {
            _recursoRepository.CreateRecurso(recurso);
            await _unitOfWork.SaveChangesAsync();
        }

        public IEnumerable<Recurso> GetRecursos()
        {
            return _recursoRepository.GetRecursos();
        }

        public Recurso? GetRecursoById(int id)
        {
            return _recursoRepository.GetRecursoById(id);
        }

        public async Task UpdateRecurso(Recurso recurso)
        {
            _recursoRepository.UpdateRecurso(recurso);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRecurso(int id)
        {
            _recursoRepository.DeleteRecurso(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
