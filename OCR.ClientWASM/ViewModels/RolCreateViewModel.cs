using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class RolCreateViewModel : BaseViewModel
    {
        private readonly IRolService _rolService;
        private readonly NavigationManager _navigation;

        public RolCreateViewModel(IRolService rolService, NavigationManager navigation)
        {
            _rolService = rolService;
            _navigation = navigation;
            Rol = new RolModel();
        }

        [Required(ErrorMessage = "El rol es requerido")]
        public RolModel Rol { get; set; }

        public async Task CreateRoleAsync()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var createdRol = await _rolService.CreateAsync(Rol);
                
                SuccessMessage = "Rol creado exitosamente";
                
                // Navegar de vuelta a la lista después de un pequeño delay
                await Task.Delay(1500);
                _navigation.NavigateTo("/roles");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al crear rol: {ex.Message}";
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
            OnPropertyChanged(nameof(Rol));
        }
    }
} 