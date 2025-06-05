using System.Net.Http.Json;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.Services
{
    public class RecursoService : IRecursoService
    {
        private readonly HttpClient _httpClient;

        public RecursoService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OCRAPI");
        }

        public async Task<IEnumerable<RecursoModel>> GetRecursosAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<RecursoModel>>("api/recursos");
            return response ?? new List<RecursoModel>();
        }

        public async Task<RecursoModel> GetRecursoByIdAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<RecursoModel>($"api/recursos/{id}");
            return response ?? new RecursoModel();
        }

        public async Task<RecursoModel> CreateRecursoAsync(RecursoModel recurso)
        {
            var response = await _httpClient.PostAsJsonAsync("api/recursos", recurso);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RecursoModel>() ?? new RecursoModel();
        }

        public async Task<RecursoModel> UpdateRecursoAsync(RecursoModel recurso)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/recursos/{recurso.Id}", recurso);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RecursoModel>() ?? new RecursoModel();
        }

        public async Task DeleteRecursoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/recursos/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}