using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class UsuariosIndexViewModel : BaseViewModel
    {
        private readonly IUsuarioService _usuarioService;
        private readonly NavigationManager _navigationManager;

        public UsuariosIndexViewModel(IUsuarioService usuarioService, NavigationManager navigationService)
        {
            _usuarioService = usuarioService;
            _navigationManager = navigationService;
        }

        #region Properties

        private List<UsuarioModel> _usuarios = new();
        public List<UsuarioModel> Usuarios
        {
            get => _usuarios;
            set
            {
                if (SetProperty(ref _usuarios, value))
                {
                    ApplyFilters();
                }
            }
        }

        private List<UsuarioModel> _usuariosFiltrados = new();
        public List<UsuarioModel> UsuariosFiltrados
        {
            get => _usuariosFiltrados;
            set => SetProperty(ref _usuariosFiltrados, value);
        }

        private UsuarioModel? _usuarioToDelete;
        public UsuarioModel? UsuarioToDelete
        {
            get => _usuarioToDelete;
            set => SetProperty(ref _usuarioToDelete, value);
        }

        private bool _isDeleting;
        public bool IsDeleting
        {
            get => _isDeleting;
            set => SetProperty(ref _isDeleting, value);
        }

        private bool? _filtroActivo;
        public bool? FiltroActivo
        {
            get => _filtroActivo;
            set
            {
                if (SetProperty(ref _filtroActivo, value))
                {
                    ApplyFilters();
                }
            }
        }

        private string _filtroTenant = string.Empty;
        public string FiltroTenant
        {
            get => _filtroTenant;
            set
            {
                if (SetProperty(ref _filtroTenant, value))
                {
                    ApplyFilters();
                }
            }
        }

        public bool HasFiltersApplied => FiltroActivo.HasValue || !string.IsNullOrEmpty(FiltroTenant);

        public int TotalUsuarios => UsuariosFiltrados?.Count ?? 0;

        #endregion

        #region Commands

        public async Task LoadUsersAsync()
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                Usuarios = await _usuarioService.GetAllAsync();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar usuarios: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void FilterByStatus(bool? activo)
        {
            FiltroActivo = activo;
        }

        public void ClearFilters()
        {
            FiltroActivo = null;
            FiltroTenant = string.Empty;
        }

        public void ViewUserDetails(int userId)
        {
            _navigationManager.NavigateTo($"/usuarios/details/{userId}");
        }

        public void EditUser(int userId)
        {
            _navigationManager.NavigateTo($"/usuarios/edit/{userId}");
        }

        public void CreateUser()
        {
            _navigationManager.NavigateTo("/registro-usuario");
        }

        public void ManageRoles(int userId)
        {
            _navigationManager.NavigateTo($"/usuarios/roles/{userId}");
        }

        public void ConfirmDelete(UsuarioModel usuario)
        {
            UsuarioToDelete = usuario;
        }

        public void CancelDelete()
        {
            UsuarioToDelete = null;
        }

        public async Task DeleteUserAsync()
        {
            if (UsuarioToDelete == null) return;

            try
            {
                IsDeleting = true;

                var success = await _usuarioService.DeleteAsync(UsuarioToDelete.Id);

                if (success)
                {
                    var usuariosList = Usuarios.ToList();
                    usuariosList.Remove(UsuarioToDelete);
                    Usuarios = usuariosList;
                    ApplyFilters();
                    UsuarioToDelete = null;
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar el usuario";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar usuario: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
            }
        }

        #endregion

        #region Private Methods

        private void ApplyFilters()
        {
            if (Usuarios == null)
            {
                UsuariosFiltrados = new List<UsuarioModel>();
                return;
            }

            UsuariosFiltrados = Usuarios.Where(u =>
                (!FiltroActivo.HasValue || u.Activo == FiltroActivo.Value) &&
                (string.IsNullOrEmpty(FiltroTenant) || u.TenantNombre.Contains(FiltroTenant, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        #endregion
    }
} 