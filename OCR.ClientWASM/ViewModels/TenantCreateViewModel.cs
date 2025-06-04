using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class TenantCreateViewModel : BaseViewModel
    {
        private readonly ITenantService _tenantService;
        private readonly NavigationManager _navigationManager;

        public TenantCreateViewModel(ITenantService tenantService, NavigationManager navigationService)
        {
            _tenantService = tenantService;
            _navigationManager = navigationService;
            TenantModel = new TenantModel();
        }

        #region Properties

        private TenantModel _tenantModel = new();
        public TenantModel TenantModel
        {
            get => _tenantModel;
            set => SetProperty(ref _tenantModel, value);
        }

        private bool _isCreating;
        public bool IsCreating
        {
            get => _isCreating;
            set => SetProperty(ref _isCreating, value);
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

        #endregion

        #region Commands

        public async Task CreateTenantAsync()
        {
            try
            {
                IsCreating = true;
                ErrorMessage = string.Empty;
                SuccessMessage = string.Empty;

                await _tenantService.CreateAsync(TenantModel);

                SuccessMessage = "¡Organización creada exitosamente! Redirigiendo...";

                // Esperar un momento para mostrar el mensaje y luego navegar
                await Task.Delay(1500);
                NavigateToTenantsList();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al crear organización: {ex.Message}";
            }
            finally
            {
                IsCreating = false;
            }
        }

        public void NavigateToTenantsList()
        {
            _navigationManager.NavigateTo("/tenants");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            TenantModel = new TenantModel();
            IsCreating = false;
            SuccessMessage = string.Empty;
        }

        #endregion
    }
}