using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.ViewModels
{
    public class RecursoFormViewModel : BaseViewModel
    {
        private readonly IRecursoService _recursoService;
        private readonly NavigationManager _navigationManager;

        public RecursoFormViewModel(IRecursoService recursoService, NavigationManager navigationService)
        {
            _recursoService = recursoService;
            _navigationManager = navigationService;
            Recurso = new RecursoModel();
        }

        #region Properties

        private int? _recursoId;
        public int? RecursoId
        {
            get => _recursoId;
            set => SetProperty(ref _recursoId, value);
        }

        private RecursoModel _recurso = new();
        public RecursoModel Recurso
        {
            get => _recurso;
            set => SetProperty(ref _recurso, value);
        }

        private bool _isSaving;
        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        private string _pageTitle = "Crear Recurso";
        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }

        public bool IsEditMode => RecursoId.HasValue && RecursoId.Value != 0;

        #endregion

        #region Commands

        public async Task InitializeAsync(int? id)
        {
            RecursoId = id;

            if (IsEditMode)
            {
                PageTitle = "Editar Recurso";
                await LoadRecursoAsync(id!.Value);
            }
            else
            {
                PageTitle = "Crear Recurso";
                Recurso = new RecursoModel();
            }
        }

        private async Task LoadRecursoAsync(int id)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                Recurso = await _recursoService.GetRecursoByIdAsync(id);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar el recurso: {ex.Message}";
                // Si hay error al cargar, navegar de vuelta a la lista
                NavigateToRecursosList();
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveRecursoAsync()
        {
            try
            {
                IsSaving = true;
                ErrorMessage = string.Empty;

                if (IsEditMode)
                {
                    await _recursoService.UpdateRecursoAsync(Recurso);
                }
                else
                {
                    await _recursoService.CreateRecursoAsync(Recurso);
                }

                NavigateToRecursosList();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar el recurso: {ex.Message}";
            }
            finally
            {
                IsSaving = false;
            }
        }

        public void NavigateToRecursosList()
        {
            _navigationManager.NavigateTo("/recursos");
        }

        public void Cancel()
        {
            NavigateToRecursosList();
        }

        public override void ResetForm()
        {
            base.ResetForm();
            RecursoId = null;
            Recurso = new RecursoModel();
            IsSaving = false;
            PageTitle = "Crear Recurso";
        }

        #endregion
    }
}