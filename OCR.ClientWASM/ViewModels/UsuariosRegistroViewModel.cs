using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class UsuariosRegistroViewModel : BaseViewModel
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IRolService _rolService;
        private readonly NavigationManager _navigationManager;

        private UsuarioModel _registroModel = new();
        private List<RolModel> _rolesDisponibles = new();
        private bool _isRegistering = false;
        private bool _isLoadingRoles = false;

        public UsuariosRegistroViewModel(
            IUsuarioService usuarioService,
            IRolService rolService,
            NavigationManager navigationManager)
        {
            _usuarioService = usuarioService;
            _rolService = rolService;
            _navigationManager = navigationManager;
        }

        public UsuarioModel RegistroModel
        {
            get => _registroModel;
            set => SetProperty(ref _registroModel, value);
        }

        public List<RolModel> RolesDisponibles
        {
            get => _rolesDisponibles;
            private set => SetProperty(ref _rolesDisponibles, value);
        }

        public bool IsRegistering
        {
            get => _isRegistering;
            private set => SetProperty(ref _isRegistering, value);
        }

        public bool IsLoadingRoles
        {
            get => _isLoadingRoles;
            private set => SetProperty(ref _isLoadingRoles, value);
        }

        public bool CanRegister => !IsRegistering && !IsBusy && !IsLoadingRoles;

        public async Task InitializeAsync()
        {
            await LoadRolesAsync();
        }

        public async Task LoadRolesAsync()
        {
            try
            {
                IsLoadingRoles = true;
                ClearMessages();

                RolesDisponibles = await _rolService.GetAvailableRolesAsync();
            }
            catch (Exception ex)
            {
                // En caso de error, usar roles por defecto para desarrollo
                RolesDisponibles = new List<RolModel>
                {
                    new RolModel { Id = 1, Nombre = "Administrador", Descripcion = "Acceso completo al sistema", Clave = "admin" },
                    new RolModel { Id = 2, Nombre = "Usuario", Descripcion = "Acceso básico al sistema", Clave = "user" },
                    new RolModel { Id = 3, Nombre = "Operador", Descripcion = "Acceso a operaciones específicas", Clave = "operator" },
                    new RolModel { Id = 4, Nombre = "Supervisor", Descripcion = "Supervisión de operaciones", Clave = "supervisor" }
                };

                ErrorMessage = $"No se pudieron cargar los roles desde el servidor. Usando roles por defecto. Error: {ex.Message}";
            }
            finally
            {
                IsLoadingRoles = false;
            }
        }

        public async Task<bool> RegisterUserAsync()
        {
            try
            {
                ClearMessages();

                // Validar el modelo
                if (!ValidateModel())
                {
                    return false;
                }

                // Validar que las contraseñas coincidan
                if (RegistroModel.Password != RegistroModel.PasswordConfirm)
                {
                    ErrorMessage = "Las contraseñas no coinciden";
                    return false;
                }

                IsRegistering = true;

                // Registrar el usuario
                await _usuarioService.CreateAsync(RegistroModel);

                SuccessMessage = "¡Usuario registrado exitosamente! Redirigiendo a la lista de usuarios...";

                // Esperar un momento para mostrar el mensaje de éxito y luego redirigir
                try
                {
                    if (!string.IsNullOrEmpty(_navigationManager.BaseUri))
                    {
                        await Task.Delay(1500);
                        // Redirigir automáticamente a la lista de usuarios
                        _navigationManager.NavigateTo("/usuarios");
                    }
                }
                catch
                {
                    // En pruebas unitarias, el NavigationManager puede no estar inicializado
                    // Esto es normal y esperado
                    ResetForm();
                }

                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error durante el registro: {ex.Message}";
                return false;
            }
            finally
            {
                IsRegistering = false;
            }
        }

        public void NavigateToUsersList()
        {
            _navigationManager.NavigateTo("/usuarios");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            RegistroModel = new UsuarioModel();  
            IsRegistering = false;
            OnPropertyChanged(nameof(RegistroModel));
        }

        public void ToggleRole(int rolId, string rolNombre, bool isSelected)
        {
            if (isSelected && !RegistroModel.Roles.ContainsKey(rolId))
            {
                RegistroModel.Roles.Add(rolId, rolNombre);
            }
            else if (!isSelected && RegistroModel.Roles.ContainsKey(rolId))
            {
                RegistroModel.Roles.Remove(rolId);
            }
            
            OnPropertyChanged(nameof(RegistroModel));
            ClearMessages();
        }

        public bool IsRoleSelected(int rolId)
        {
            return RegistroModel.Roles.ContainsKey(rolId);
        }

        private bool ValidateModel()
        {
            var validationContext = new ValidationContext(RegistroModel);
            var validationResults = new List<ValidationResult>();

            // Validar campos básicos
            bool isValid = Validator.TryValidateObject(RegistroModel, validationContext, validationResults, true);

            // Validaciones adicionales para registro (contraseñas obligatorias)
            if (string.IsNullOrWhiteSpace(RegistroModel.Password))
            {
                validationResults.Add(new ValidationResult("La contraseña es requerida", new[] { nameof(RegistroModel.Password) }));
                isValid = false;
            }
            //else if (RegistroModel.Password.Length < 8)
            //{
            //    validationResults.Add(new ValidationResult("La contraseña debe tener al menos 8 caracteres", new[] { nameof(RegistroModel.Password) }));
            //    isValid = false;
            //}

            if (string.IsNullOrWhiteSpace(RegistroModel.PasswordConfirm))
            {
                validationResults.Add(new ValidationResult("La confirmación de contraseña es requerida", new[] { nameof(RegistroModel.PasswordConfirm) }));
                isValid = false;
            }

            //Validar el rol
            if (RegistroModel.Roles.Count == 0)
            {
                validationResults.Add(new ValidationResult("Debe seleccionar al menos un rol", new[] { nameof(RegistroModel.Roles) }));
                isValid = false;
            }

            if (!isValid)
            {
                var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
                ErrorMessage = string.Join("; ", errors);
            }

            return isValid;
        }

        // Propiedades para binding directo en la vista
        public string Nombre
        {
            get => RegistroModel.Nombre;
            set
            {
                RegistroModel.Nombre = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string Apellido
        {
            get => RegistroModel.Apellido;
            set
            {
                RegistroModel.Apellido = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string Email
        {
            get => RegistroModel.Email;
            set
            {
                RegistroModel.Email = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string Password
        {
            get => RegistroModel.Password;
            set
            {
                RegistroModel.Password = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string PasswordConfirm
        {
            get => RegistroModel.PasswordConfirm;
            set
            {
                RegistroModel.PasswordConfirm = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public bool Activo
        {
            get => RegistroModel.Activo;
            set
            {
                RegistroModel.Activo = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }
    }
} 