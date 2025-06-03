using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface IRolService
    {
        Task<List<RolModel>> GetAllAsync();
        Task<RolModel?> GetByIdAsync(int id);
        Task<List<RolModel>> GetAvailableRolesAsync();
    }
} 