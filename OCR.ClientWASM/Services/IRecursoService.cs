using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IRecursoService
    {
        Task<IEnumerable<RecursoModel>> GetRecursosAsync();
        Task<RecursoModel> GetRecursoByIdAsync(int id);
        Task<RecursoModel> CreateRecursoAsync(RecursoModel recurso);
        Task<RecursoModel> UpdateRecursoAsync(RecursoModel recurso);
        Task DeleteRecursoAsync(int id);
    }
}