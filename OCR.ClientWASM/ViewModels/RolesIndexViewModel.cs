using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel;

namespace OCR.ClientWASM.ViewModels
{
    public class RolesIndexViewModel : BaseViewModel
    {
        private readonly IRolService _rolService;
        private readonly NavigationManager _navigation;

        public RolesIndexViewModel(IRolService rolService, NavigationManager navigation)
        {
            _rolService = rolService;
            _navigation = navigation;
        }

        // Propiedades principales
        public List<RolModel> Roles { get; private set; } = new();
        public List<RolModel> RolesFiltrados => string.IsNullOrEmpty(FiltroTexto) 
            ? Roles 
            : Roles.Where(r => r.Nombre.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                               r.Descripcion.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                               r.Clave.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase)).ToList();

        // Filtros
        public string FiltroTexto { get; set; } = string.Empty;
        public bool HasFiltersApplied => !string.IsNullOrEmpty(FiltroTexto);

        // Estado de eliminación
        public RolModel? RolToDelete { get; private set; }
        public bool IsDeleting { get; private set; }

        // Métricas
        public int TotalRoles => Roles.Count;

        public async Task InitializeAsync()
        {
            await LoadRoles();
        }

        public async Task LoadRoles()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                Roles = await _rolService.GetAllAsync();
                
                OnPropertyChanged(nameof(Roles));
                OnPropertyChanged(nameof(RolesFiltrados));
                OnPropertyChanged(nameof(TotalRoles));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar roles: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void CreateRole()
        {
            _navigation.NavigateTo("/roles/create");
        }

        public void EditRole(int roleId)
        {
            _navigation.NavigateTo($"/roles/edit/{roleId}");
        }

        public void ViewRoleDetails(int roleId)
        {
            _navigation.NavigateTo($"/roles/details/{roleId}");
        }

        public void ManagePermissions(int roleId)
        {
            _navigation.NavigateTo($"/roles/{roleId}/permisos");
        }

        public void ApplyFilter(string filtro)
        {
            FiltroTexto = filtro;
            OnPropertyChanged(nameof(FiltroTexto));
            OnPropertyChanged(nameof(RolesFiltrados));
            OnPropertyChanged(nameof(HasFiltersApplied));
        }

        public void ClearFilters()
        {
            FiltroTexto = string.Empty;
            OnPropertyChanged(nameof(FiltroTexto));
            OnPropertyChanged(nameof(RolesFiltrados));
            OnPropertyChanged(nameof(HasFiltersApplied));
        }

        public void ConfirmDelete(RolModel rol)
        {
            RolToDelete = rol;
            OnPropertyChanged(nameof(RolToDelete));
        }

        public void CancelDelete()
        {
            RolToDelete = null;
            OnPropertyChanged(nameof(RolToDelete));
        }

        public async Task DeleteRoleAsync()
        {
            if (RolToDelete == null) return;

            try
            {
                IsDeleting = true;
                OnPropertyChanged(nameof(IsDeleting));

                var success = await _rolService.DeleteAsync(RolToDelete.Id);
                
                if (success)
                {
                    Roles.Remove(RolToDelete);
                    OnPropertyChanged(nameof(Roles));
                    OnPropertyChanged(nameof(RolesFiltrados));
                    OnPropertyChanged(nameof(TotalRoles));
                    
                    RolToDelete = null;
                    OnPropertyChanged(nameof(RolToDelete));
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar el rol. Puede que esté siendo utilizado por usuarios.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar rol: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
                OnPropertyChanged(nameof(IsDeleting));
            }
        }
    }
} 