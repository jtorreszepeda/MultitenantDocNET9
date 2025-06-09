using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel;

namespace OCR.ClientWASM.ViewModels
{
    public class PermisosIndexViewModel : BaseViewModel
    {
        private readonly IPermisoService _permisoService;
        private readonly NavigationManager _navigation;

        public PermisosIndexViewModel(IPermisoService permisoService, NavigationManager navigation)
        {
            _permisoService = permisoService;
            _navigation = navigation;
            // Inicializar estado inicial limpio
            Permisos = new List<PermisoModel>();
            FiltroTexto = string.Empty;
        }

        // Propiedades principales
        private List<PermisoModel> _permisos = new();
        public List<PermisoModel> Permisos 
        { 
            get => _permisos;
            private set => SetProperty(ref _permisos, value);
        }

        public List<PermisoModel> PermisosFiltrados => string.IsNullOrEmpty(FiltroTexto) 
            ? Permisos 
            : Permisos.Where(p => p.Nombre.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                                  p.Descripcion.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                                  p.Clave.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase)).ToList();

        // Filtros
        private string _filtroTexto = string.Empty;
        public string FiltroTexto 
        { 
            get => _filtroTexto;
            set
            {
                if (SetProperty(ref _filtroTexto, value))
                {
                    OnPropertyChanged(nameof(PermisosFiltrados));
                    OnPropertyChanged(nameof(HasFiltersApplied));
                }
            }
        }

        public bool HasFiltersApplied => !string.IsNullOrEmpty(FiltroTexto);

        // Estado de eliminación
        private PermisoModel? _permisoToDelete;
        public PermisoModel? PermisoToDelete 
        { 
            get => _permisoToDelete;
            private set => SetProperty(ref _permisoToDelete, value);
        }

        private bool _isDeleting;
        public bool IsDeleting 
        { 
            get => _isDeleting;
            private set => SetProperty(ref _isDeleting, value);
        }

        // Métricas
        public int TotalPermisos => Permisos.Count;

        public async Task InitializeAsync()
        {
            await LoadPermisos();
        }

        public async Task LoadPermisos()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var permisos = await _permisoService.GetAllAsync();
                Permisos = permisos ?? new List<PermisoModel>();
                
                OnPropertyChanged(nameof(PermisosFiltrados));
                OnPropertyChanged(nameof(TotalPermisos));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar permisos: {ex.Message}";
                Permisos = new List<PermisoModel>(); // Asegurar estado limpio en caso de error
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void CreatePermiso()
        {
            _navigation.NavigateTo("/permisos/create");
        }

        public void EditPermiso(int permisoId)
        {
            _navigation.NavigateTo($"/permisos/edit/{permisoId}");
        }

        public void ViewPermisoDetails(int permisoId)
        {
            _navigation.NavigateTo($"/permisos/details/{permisoId}");
        }

        public void ApplyFilter(string filtro)
        {
            FiltroTexto = filtro;
        }

        public void ClearFilters()
        {
            FiltroTexto = string.Empty;
        }

        public void ConfirmDelete(PermisoModel permiso)
        {
            PermisoToDelete = permiso;
        }

        public void CancelDelete()
        {
            PermisoToDelete = null;
        }

        public async Task DeletePermisoAsync()
        {
            if (PermisoToDelete == null) return;

            try
            {
                IsDeleting = true;
                ClearMessages();

                var success = await _permisoService.DeleteAsync(PermisoToDelete.Id);

                if (success)
                {
                    var permisosList = Permisos.ToList();
                    permisosList.Remove(PermisoToDelete);
                    Permisos = permisosList;
                    PermisoToDelete = null;
                    SuccessMessage = "Permiso eliminado exitosamente";
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar el permiso";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar permiso: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
            }
        }
    }
} 