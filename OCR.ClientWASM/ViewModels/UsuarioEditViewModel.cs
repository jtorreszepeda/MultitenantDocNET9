using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class UsuarioEditViewModel : BaseViewModel
    {
        private readonly IUsuarioService _usuarioService;
        private readonly NavigationManager _navigationManager;
        private readonly IAuthService _authService;

        public UsuarioEditViewModel(IUsuarioService usuarioService, NavigationManager navigationService, IAuthService authService)
        {
            _usuarioService = usuarioService;
            _navigationManager = navigationService;
            _authService = authService;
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

        // Nuevas propiedades para gestión de roles
        private List<RolModel> _availableRoles = new();
        public List<RolModel> AvailableRoles
        {
            get => _availableRoles;
            set => SetProperty(ref _availableRoles, value);
        }

        private bool _showRoleManagement;
        public bool ShowRoleManagement
        {
            get => _showRoleManagement;
            set => SetProperty(ref _showRoleManagement, value);
        }

        private bool _isLoadingRoles;
        public bool IsLoadingRoles
        {
            get => _isLoadingRoles;
            set => SetProperty(ref _isLoadingRoles, value);
        }

        private bool _isSavingRoles;
        public bool IsSavingRoles
        {
            get => _isSavingRoles;
            set => SetProperty(ref _isSavingRoles, value);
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
                        FechaModificacion = usuario.FechaModificacion,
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

                // Verificar permisos antes de realizar la actualización
                var canEditUsers = await _authService.HasPermissionAsync("USUARIOS_EDITAR") 
                                  || await _authService.IsAdminTenantAsync() 
                                  || await _authService.IsSuperAdminAsync();

                if (!canEditUsers)
                {
                    ErrorMessage = "No tienes permisos para editar usuarios.";
                    return;
                }

                // Recargar los datos actualizados del servidor antes de mostrar
                var usuarioActualizado = await _usuarioService.UpdateAsync(UsuarioModel.Id, UsuarioModel);
                
                // Actualizar el modelo con los datos más recientes del servidor
                if (usuarioActualizado != null)
                {
                    UsuarioModel.FechaModificacion = usuarioActualizado.FechaModificacion;
                    UsuarioModel.FechaCreacion = usuarioActualizado.FechaCreacion;
                    UsuarioModel.TenantNombre = usuarioActualizado.TenantNombre;
                    UsuarioModel.Roles = usuarioActualizado.Roles;
                }

                SuccessMessage = "¡Usuario actualizado exitosamente!";

                // Esperar un momento para mostrar el mensaje
                await Task.Delay(1500);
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

        public async Task ToggleRoleManagementAsync()
        {
            // Verificar permisos antes de mostrar la gestión de roles
            var canManageRoles = await _authService.HasPermissionAsync("USUARIOS_ASIGNAR_ROLES") 
                                || await _authService.IsAdminTenantAsync() 
                                || await _authService.IsSuperAdminAsync();

            if (!canManageRoles)
            {
                ErrorMessage = "No tienes permisos para gestionar roles de usuarios.";
                return;
            }

            if (!ShowRoleManagement)
            {
                await LoadAvailableRolesAsync();
            }
            ShowRoleManagement = !ShowRoleManagement;
        }

        private async Task LoadAvailableRolesAsync()
        {
            try
            {
                IsLoadingRoles = true;
                ErrorMessage = string.Empty;

                AvailableRoles = await _usuarioService.GetAvailableRolesAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar roles disponibles: {ex.Message}";
            }
            finally
            {
                IsLoadingRoles = false;
            }
        }

        public async Task AssignRoleAsync(int rolId)
        {
            if (UsuarioModel == null) return;

            try
            {
                IsSavingRoles = true;
                ErrorMessage = string.Empty;

                // Verificar permisos antes de asignar rol
                var canManageRoles = await _authService.HasPermissionAsync("USUARIOS_ASIGNAR_ROLES") 
                                    || await _authService.IsAdminTenantAsync() 
                                    || await _authService.IsSuperAdminAsync();

                if (!canManageRoles)
                {
                    ErrorMessage = "No tienes permisos para asignar roles a usuarios.";
                    return;
                }

                var success = await _usuarioService.AssignRoleToUserAsync(UsuarioModel.Id, rolId);
                
                if (success)
                {
                    // Recargar los datos del usuario para obtener los roles actualizados
                    await LoadUserAsync(UsuarioModel.Id);
                    SuccessMessage = "Rol asignado exitosamente";
                    
                    // Limpiar mensaje después de un tiempo
                    await Task.Delay(2000);
                    SuccessMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Error al asignar el rol";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al asignar rol: {ex.Message}";
            }
            finally
            {
                IsSavingRoles = false;
            }
        }

        public async Task RemoveRoleAsync(int rolId)
        {
            if (UsuarioModel == null) return;

            try
            {
                IsSavingRoles = true;
                ErrorMessage = string.Empty;

                // Verificar permisos antes de remover rol
                var canManageRoles = await _authService.HasPermissionAsync("USUARIOS_ASIGNAR_ROLES") 
                                    || await _authService.IsAdminTenantAsync() 
                                    || await _authService.IsSuperAdminAsync();

                if (!canManageRoles)
                {
                    ErrorMessage = "No tienes permisos para remover roles de usuarios.";
                    return;
                }

                var success = await _usuarioService.RemoveRoleFromUserAsync(UsuarioModel.Id, rolId);
                
                if (success)
                {
                    // Recargar los datos del usuario para obtener los roles actualizados
                    await LoadUserAsync(UsuarioModel.Id);
                    SuccessMessage = "Rol removido exitosamente";
                    
                    // Limpiar mensaje después de un tiempo
                    await Task.Delay(2000);
                    SuccessMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Error al remover el rol";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al remover rol: {ex.Message}";
            }
            finally
            {
                IsSavingRoles = false;
            }
        }

        public bool UserHasRole(int rolId)
        {
            return UsuarioModel?.Roles?.ContainsKey(rolId) ?? false;
        }

        public void NavigateToUsersList()
        {
            _navigationManager.NavigateTo("/usuarios");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            UsuarioModel = null;
            UserId = 0;
            IsSaving = false;
            SuccessMessage = string.Empty;
            AvailableRoles = new List<RolModel>();
            ShowRoleManagement = false;
            IsLoadingRoles = false;
            IsSavingRoles = false;
        }

        #endregion
    }
}