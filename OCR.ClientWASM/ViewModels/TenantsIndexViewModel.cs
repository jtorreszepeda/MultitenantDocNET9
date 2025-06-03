using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class TenantsIndexViewModel : BaseViewModel
    {
        private readonly ITenantService _tenantService;
        private readonly NavigationManager _navigationManager;

        public TenantsIndexViewModel(ITenantService tenantService, NavigationManager navigationService)
        {
            _tenantService = tenantService;
            _navigationManager = navigationService;
        }

        #region Properties

        private List<TenantModel> _tenants = new();
        public List<TenantModel> Tenants
        {
            get => _tenants;
            set => SetProperty(ref _tenants, value);
        }

        private TenantModel? _tenantToDelete;
        public TenantModel? TenantToDelete
        {
            get => _tenantToDelete;
            set => SetProperty(ref _tenantToDelete, value);
        }

        private bool _isDeleting;
        public bool IsDeleting
        {
            get => _isDeleting;
            set => SetProperty(ref _isDeleting, value);
        }

        public bool HasTenants => Tenants?.Any() == true;

        public int TotalTenants => Tenants?.Count ?? 0;

        public bool ShowDeleteModal => TenantToDelete != null;

        #endregion

        #region Commands

        public async Task LoadTenantsAsync()
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                Tenants = await _tenantService.GetAllAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar organizaciones: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void CreateTenant()
        {
            _navigationManager.NavigateTo("/tenants/create");
        }

        public void EditTenant(int tenantId)
        {
            _navigationManager.NavigateTo($"/tenants/edit/{tenantId}");
        }

        public void ViewUsers(int tenantId)
        {
            _navigationManager.NavigateTo($"/usuarios?tenantId={tenantId}");
        }

        public void ConfirmDelete(TenantModel tenant)
        {
            TenantToDelete = tenant;
        }

        public void CancelDelete()
        {
            TenantToDelete = null;
        }

        public async Task DeleteTenantAsync()
        {
            if (TenantToDelete == null) return;

            try
            {
                IsDeleting = true;
                ErrorMessage = string.Empty;

                var success = await _tenantService.DeleteAsync(TenantToDelete.Id);

                if (success)
                {
                    var tenantsList = Tenants.ToList();
                    tenantsList.Remove(TenantToDelete);
                    Tenants = tenantsList;
                    TenantToDelete = null;
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar la organización";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar organización: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
            }
        }

        #endregion
    }
}