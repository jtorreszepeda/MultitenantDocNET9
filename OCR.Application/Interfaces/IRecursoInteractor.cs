using OCR.Domain.Entities;

namespace OCR.Application.Interfaces
{
    public interface IRecursoInteractor
    {
        Task CreateRecurso(Recurso recurso);
        IEnumerable<Recurso> GetRecursos();
        Recurso? GetRecursoById(int id);
        Task UpdateRecurso(Recurso recurso);
        Task DeleteRecurso(int id);
    }
}