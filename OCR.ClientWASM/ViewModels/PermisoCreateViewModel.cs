using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class PermisoCreateViewModel : BaseViewModel
    {
        private readonly IPermisoService _permisoService;
        private readonly NavigationManager _navigation;

        public PermisoCreateViewModel(IPermisoService permisoService, NavigationManager navigation)
        {
            _permisoService = permisoService;
            _navigation = navigation;
            Permiso = new PermisoModel();
        }

        [Required(ErrorMessage = "El permiso es requerido")]
        public PermisoModel Permiso { get; set; }

        public async Task CreatePermisoAsync()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var createdPermiso = await _permisoService.CreateAsync(Permiso);
                
                SuccessMessage = "Permiso creado exitosamente";
                
                // Navegar de vuelta a la lista después de un pequeño delay
                await Task.Delay(1500);
                _navigation.NavigateTo("/permisos");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al crear permiso: {ex.Message}";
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
            OnPropertyChanged(nameof(Permiso));
        }
    }
} 