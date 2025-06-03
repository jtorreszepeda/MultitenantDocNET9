using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class UsuarioEditViewModel : BaseViewModel
    {
        private readonly IUsuarioService _usuarioService;
        private readonly NavigationManager _navigationManager;

        public UsuarioEditViewModel(IUsuarioService usuarioService, NavigationManager navigationService)
        {
            _usuarioService = usuarioService;
            _navigationManager = navigationService;
        }

        #region Properties

        private int _userId;
        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        private UsuarioModel? _usuarioModel;
        public UsuarioModel? UsuarioModel
        {
            get => _usuarioModel;
            set => SetProperty(ref _usuarioModel, value);
        }

        private bool _isSaving;
        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

        public bool IsUserNotFound => !IsBusy && UsuarioModel == null && !HasError;

        #endregion

        #region Commands

        public async Task LoadUserAsync(int userId)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;
                UserId = userId;

                var usuario = await _usuarioService.GetByIdAsync(userId);

                if (usuario != null)
                {
                    UsuarioModel = new UsuarioModel
                    {
                        Id = usuario.Id,
                        Nombre = usuario.Nombre,
                        Apellido = usuario.Apellido,
                        Email = usuario.Email,
                        Activo = usuario.Activo,
                        FechaCreacion = usuario.FechaCreacion,
                        UltimoAcceso = usuario.UltimoAcceso,
                        TenantNombre = usuario.TenantNombre,
                        Roles = usuario.Roles
                    };
                }
                // Si no se encuentra, UsuarioModel queda null
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar usuario: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveUserAsync()
        {
            if (UsuarioModel == null) return;

            try
            {
                IsSaving = true;
                ErrorMessage = string.Empty;
                SuccessMessage = string.Empty;

                await _usuarioService.UpdateAsync(UsuarioModel.Id, UsuarioModel);

                SuccessMessage = "¡Usuario actualizado exitosamente! Redirigiendo...";

                // Esperar un momento para mostrar el mensaje y luego navegar
                await Task.Delay(1500);
                NavigateToUsersList();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar usuario: {ex.Message}";
            }
            finally
            {
                IsSaving = false;
            }
        }

        public void NavigateToUsersList()
        {
            _navigationManager.NavigateTo("/usuarios");
        }

        public void NavigateToManageRoles()
        {
            if (UsuarioModel != null)
            {
                _navigationManager.NavigateTo($"/usuarios/roles/{UsuarioModel.Id}");
            }
        }

        #endregion
    }
}