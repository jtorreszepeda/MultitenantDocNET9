using OCR.Domain.Entities;

namespace OCR.Domain.Interfaces
{
    public interface IRecursoRepository
    {
        void CreateRecurso(Recurso usuario);
        IEnumerable<Recurso> GetRecursos();
        Recurso? GetRecursoById(int id);
        void UpdateRecurso(Recurso usuario);
        void DeleteRecurso(int id);
    }
}
