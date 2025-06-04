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
        }

        // Propiedades principales
        public List<PermisoModel> Permisos { get; private set; } = new();
        public List<PermisoModel> PermisosFiltrados => string.IsNullOrEmpty(FiltroTexto) 
            ? Permisos 
            : Permisos.Where(p => p.Nombre.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                                  p.Descripcion.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                                  p.Clave.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase)).ToList();

        // Filtros
        public string FiltroTexto { get; set; } = string.Empty;
        public bool HasFiltersApplied => !string.IsNullOrEmpty(FiltroTexto);

        // Estado de eliminación
        public PermisoModel? PermisoToDelete { get; private set; }
        public bool IsDeleting { get; private set; }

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

                Permisos = await _permisoService.GetAllAsync();
                
                OnPropertyChanged(nameof(Permisos));
                OnPropertyChanged(nameof(PermisosFiltrados));
                OnPropertyChanged(nameof(TotalPermisos));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar permisos: {ex.Message}";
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
            OnPropertyChanged(nameof(FiltroTexto));
            OnPropertyChanged(nameof(PermisosFiltrados));
            OnPropertyChanged(nameof(HasFiltersApplied));
        }

        public void ClearFilters()
        {
            FiltroTexto = string.Empty;
            OnPropertyChanged(nameof(FiltroTexto));
            OnPropertyChanged(nameof(PermisosFiltrados));
            OnPropertyChanged(nameof(HasFiltersApplied));
        }

        public void ConfirmDelete(PermisoModel permiso)
        {
            PermisoToDelete = permiso;
            OnPropertyChanged(nameof(PermisoToDelete));
        }

        public void CancelDelete()
        {
            PermisoToDelete = null;
            OnPropertyChanged(nameof(PermisoToDelete));
        }

        public async Task DeletePermisoAsync()
        {
            if (PermisoToDelete == null) return;

            try
            {
                IsDeleting = true;
                OnPropertyChanged(nameof(IsDeleting));

                var success = await _permisoService.DeleteAsync(PermisoToDelete.Id);
                
                if (success)
                {
                    Permisos.Remove(PermisoToDelete);
                    OnPropertyChanged(nameof(Permisos));
                    OnPropertyChanged(nameof(PermisosFiltrados));
                    OnPropertyChanged(nameof(TotalPermisos));
                    
                    PermisoToDelete = null;
                    OnPropertyChanged(nameof(PermisoToDelete));
                }
                else
                {
                    ErrorMessage = "No se pudo eliminar el permiso. Puede que esté siendo utilizado por roles.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar permiso: {ex.Message}";
            }
            finally
            {
                IsDeleting = false;
                OnPropertyChanged(nameof(IsDeleting));
            }
        }
    }
} 