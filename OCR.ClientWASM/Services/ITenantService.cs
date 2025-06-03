using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public interface ITenantService
    {
        Task<List<TenantModel>> GetAllAsync();
        Task<TenantModel?> GetByIdAsync(int id);
        Task<TenantModel> CreateAsync(TenantModel tenant);
        Task<TenantModel> UpdateAsync(int id, TenantModel tenant);
        Task<bool> DeleteAsync(int id);
        Task<TenantModel> RegisterWithAdminAsync(TenantRegistroModel tenantRegistro);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
    }
}