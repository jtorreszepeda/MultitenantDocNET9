using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;

namespace OCR.ClientWASM.ViewModels
{
    public class TenantEditViewModel : BaseViewModel
    {
        private readonly ITenantService _tenantService;
        private readonly NavigationManager _navigationManager;

        public TenantEditViewModel(ITenantService tenantService, NavigationManager navigationService)
        {
            _tenantService = tenantService;
            _navigationManager = navigationService;
        }

        #region Properties

        private int _tenantId;
        public int TenantId
        {
            get => _tenantId;
            set => SetProperty(ref _tenantId, value);
        }

        private TenantModel? _tenantModel;
        public TenantModel? TenantModel
        {
            get => _tenantModel;
            set => SetProperty(ref _tenantModel, value);
        }

        private bool _isSaving;
        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

        public bool IsTenantNotFound => !IsBusy && TenantModel == null && !HasError;

        #endregion

        #region Commands

        public async Task LoadTenantAsync(int tenantId)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;
                TenantId = tenantId;

                var tenant = await _tenantService.GetByIdAsync(tenantId);

                if (tenant != null)
                {
                    TenantModel = new TenantModel
                    {
                        Id = tenant.Id,
                        Nombre = tenant.Nombre,
                        Clave = tenant.Clave,
                        Descripcion = tenant.Descripcion,
                        Activo = tenant.Activo,
                        FechaCreacion = tenant.FechaCreacion,
                        CantidadUsuarios = tenant.CantidadUsuarios
                    };
                }
                // Si no se encuentra, TenantModel queda null
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar organización: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveTenantAsync()
        {
            if (TenantModel == null) return;

            try
            {
                IsSaving = true;
                ErrorMessage = string.Empty;
                SuccessMessage = string.Empty;

                await _tenantService.UpdateAsync(TenantModel.Id, TenantModel);

                SuccessMessage = "¡Organización actualizada exitosamente! Redirigiendo...";

                // Esperar un momento para mostrar el mensaje y luego navegar
                await Task.Delay(1500);
                NavigateToTenantsList();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar organización: {ex.Message}";
            }
            finally
            {
                IsSaving = false;
            }
        }

        public void NavigateToTenantsList()
        {
            _navigationManager.NavigateTo("/tenants");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            TenantModel = null;
            TenantId = 0;
            IsSaving = false;
            SuccessMessage = string.Empty;
        }

        #endregion
    }
}