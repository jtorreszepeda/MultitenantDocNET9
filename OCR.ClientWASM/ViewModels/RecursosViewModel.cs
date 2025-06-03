using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class RecursosViewModel : BaseViewModel
    {
        private readonly IRecursoService _recursoService;
        private readonly NavigationManager _navigationManager;

        public RecursosViewModel(IRecursoService recursoService, NavigationManager navigationService)
        {
            _recursoService = recursoService;
            _navigationManager = navigationService;
        }

        #region Properties

        private IEnumerable<RecursoModel>? _recursos;
        public IEnumerable<RecursoModel>? Recursos
        {
            get => _recursos;
            set => SetProperty(ref _recursos, value);
        }

        private int _currentCount;
        public int CurrentCount
        {
            get => _currentCount;
            set => SetProperty(ref _currentCount, value);
        }

        public bool HasRecursos => Recursos?.Any() == true;

        public int TotalRecursos => Recursos?.Count() ?? 0;

        #endregion

        #region Commands

        public async Task LoadRecursosAsync()
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                Recursos = await _recursoService.GetRecursosAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar recursos: {ex.Message}";
                Recursos = new List<RecursoModel>();
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void IncrementCount()
        {
            CurrentCount++;
        }

        public void CreateNew()
        {
            _navigationManager.NavigateTo("/recursos/editar");
        }

        public void EditRecurso(int id)
        {
            _navigationManager.NavigateTo($"/recursos/editar/{id}");
        }

        public async Task<bool> ConfirmDeleteAsync(string message)
        {
            // Esta funcionalidad requiere JSRuntime, se manejará en la vista
            return true;
        }

        public async Task DeleteRecursoAsync(int id)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                await _recursoService.DeleteRecursoAsync(id);
                await LoadRecursosAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar recurso: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion
    }
}