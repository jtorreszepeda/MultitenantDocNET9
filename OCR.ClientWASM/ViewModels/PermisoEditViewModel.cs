using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class PermisoEditViewModel : BaseViewModel
    {
        private readonly IPermisoService _permisoService;
        private readonly NavigationManager _navigation;

        public PermisoEditViewModel(IPermisoService permisoService, NavigationManager navigation)
        {
            _permisoService = permisoService;
            _navigation = navigation;
            Permiso = new PermisoModel();
        }

        [Required(ErrorMessage = "El permiso es requerido")]
        public PermisoModel Permiso { get; set; }

        public int PermisoId { get; set; }

        public async Task LoadPermisoAsync(int permisoId)
        {
            try
            {
                IsBusy = true;
                ClearMessages();
                PermisoId = permisoId;

                var permiso = await _permisoService.GetByIdAsync(permisoId);
                if (permiso != null)
                {
                    Permiso = permiso;
                    OnPropertyChanged(nameof(Permiso));
                }
                else
                {
                    ErrorMessage = "Permiso no encontrado";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar permiso: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task UpdatePermisoAsync()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var updatedPermiso = await _permisoService.UpdateAsync(Permiso);
                
                SuccessMessage = "Permiso actualizado exitosamente";
                
                // Navegar de vuelta a la lista después de un pequeño delay
                await Task.Delay(1500);
                _navigation.NavigateTo("/permisos");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar permiso: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void Cancel()
        {
            _navigation.NavigateTo("/permisos");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            Permiso = new PermisoModel();
            PermisoId = 0;
            OnPropertyChanged(nameof(Permiso));
        }
    }
} 