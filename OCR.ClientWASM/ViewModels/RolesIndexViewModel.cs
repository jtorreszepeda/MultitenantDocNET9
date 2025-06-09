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
            // Inicializar estado inicial limpio
            Roles = new List<RolModel>();
            FiltroTexto = string.Empty;
        }

        // Propiedades principales
        private List<RolModel> _roles = new();
        public List<RolModel> Roles 
        { 
            get => _roles;
            private set => SetProperty(ref _roles, value);
        }

        public List<RolModel> RolesFiltrados => string.IsNullOrEmpty(FiltroTexto) 
            ? Roles 
            : Roles.Where(r => r.Nombre.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                               r.Descripcion.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                               r.Clave.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase)).ToList();

        // Filtros
        private string _filtroTexto = string.Empty;
        public string FiltroTexto 
        { 
            get => _filtroTexto;
            set
            {
                if (SetProperty(ref _filtroTexto, value))
                {
                    OnPropertyChanged(nameof(RolesFiltrados));
                    OnPropertyChanged(nameof(HasFiltersApplied));
                }
            }
        }

        public bool HasFiltersApplied => !string.IsNullOrEmpty(FiltroTexto);

        // Estado de eliminación
        private RolModel? _rolToDelete;
        public RolModel? RolToDelete 
        { 
            get => _rolToDelete;
            private set => SetProperty(ref _rolToDelete, value);
        }

        private bool _isDeleting;
        public bool IsDeleting 
        { 
            get => _isDeleting;
            private set => SetProperty(ref _isDeleting, value);
        }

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

                var roles = await _rolService.GetAllAsync();
                Roles = roles ?? new List<RolModel>();
                
                OnPropertyChanged(nameof(RolesFiltrados));
                OnPropertyChanged(nameof(TotalRoles));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar roles: {ex.Message}";
                Roles = new List<RolModel>(); // Asegurar estado limpio en caso de error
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
        }

        public void ClearFilters()
        {
            FiltroTexto = string.Empty;
        }

        public void ConfirmDelete(RolModel rol)
        {
            RolToDelete = rol;
        }

        public void CancelDelete()
        {
            RolToDelete = null;
        }

        public async Task DeleteRoleAsync()
        {
            if (RolToDelete == null) return;

            try
            {
                IsDeleting = true;
                ClearMessages();

                var success = await _rolService.DeleteAsync(RolToDelete.Id);

                if (success)
                {
                    var rolesList = Roles.ToList();
                    rolesList.Remove(RolToDelete);
                    Roles = rolesList;
                    RolToDelete = null;
                    SuccessMessage = "Rol eliminado exitosamente";
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar el rol";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar rol: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
            }
        }
    }
} 