using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class RolEditViewModel : BaseViewModel
    {
        private readonly IRolService _rolService;
        private readonly NavigationManager _navigation;

        public RolEditViewModel(IRolService rolService, NavigationManager navigation)
        {
            _rolService = rolService;
            _navigation = navigation;
            Rol = new RolModel();
        }

        [Required(ErrorMessage = "El rol es requerido")]
        public RolModel Rol { get; set; }

        public int RolId { get; set; }

        public async Task LoadRoleAsync(int rolId)
        {
            try
            {
                IsBusy = true;
                ClearMessages();
                RolId = rolId;

                var rol = await _rolService.GetByIdAsync(rolId);
                if (rol != null)
                {
                    Rol = rol;
                    OnPropertyChanged(nameof(Rol));
                }
                else
                {
                    ErrorMessage = "Rol no encontrado";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar rol: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task UpdateRoleAsync()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var updatedRol = await _rolService.UpdateAsync(Rol);
                
                SuccessMessage = "Rol actualizado exitosamente";
                
                // Navegar de vuelta a la lista después de un pequeño delay
                await Task.Delay(1500);
                _navigation.NavigateTo("/roles");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar rol: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void Cancel()
        {
            _navigation.NavigateTo("/roles");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            Rol = new RolModel();
            RolId = 0;
            OnPropertyChanged(nameof(Rol));
        }
    }
} 