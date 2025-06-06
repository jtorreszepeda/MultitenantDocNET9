using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class TenantRegistroViewModel : BaseViewModel
    {
        private readonly ITenantService _tenantService;
        private readonly NavigationManager _navigationManager;

        private TenantRegistroModel _registroModel = new();
        private bool _isRegistering = false;

        public TenantRegistroViewModel(
            ITenantService tenantService,
            NavigationManager navigationManager)
        {
            _tenantService = tenantService;
            _navigationManager = navigationManager;
        }

        public TenantRegistroModel RegistroModel
        {
            get => _registroModel;
            set => SetProperty(ref _registroModel, value);
        }

        public bool IsRegistering
        {
            get => _isRegistering;
            private set => SetProperty(ref _isRegistering, value);
        }

        public async Task<bool> RegisterTenantAsync()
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
                if (RegistroModel.AdminPassword != RegistroModel.AdminPasswordConfirm)
                {
                    ErrorMessage = "Las contraseñas no coinciden";
                    return false;
                }

                IsRegistering = true;

                // Registrar el tenant
                await _tenantService.RegisterWithAdminAsync(RegistroModel);

                SuccessMessage = "¡Organización registrada exitosamente! Redirigiendo al login...";
                
                // Esperar un momento para mostrar el mensaje
                await Task.Delay(2000);
                
                // Redirigir al login
                _navigationManager.NavigateTo("/login");
                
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

        public void NavigateToLogin()
        {
            _navigationManager.NavigateTo("/login");
        }

        public override void ResetForm()
        {
            base.ResetForm();
            RegistroModel = new TenantRegistroModel();
            IsRegistering = false;
            OnPropertyChanged(nameof(RegistroModel));
        }

        private bool ValidateModel()
        {
            var validationContext = new ValidationContext(RegistroModel);
            var validationResults = new List<ValidationResult>();
            
            bool isValid = Validator.TryValidateObject(RegistroModel, validationContext, validationResults, true);
            
            if (!isValid)
            {
                var errors = validationResults.Select(vr => vr.ErrorMessage).ToList();
                ErrorMessage = string.Join("; ", errors);
            }
            
            return isValid;
        }

        public bool CanRegister => !IsRegistering && !IsBusy;

        // Propiedades para binding directo en la vista
        public string TenantNombre
        {
            get => RegistroModel.TenantNombre;
            set
            {
                RegistroModel.TenantNombre = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string TenantClave
        {
            get => RegistroModel.TenantClave;
            set
            {
                RegistroModel.TenantClave = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string TenantDescripcion
        {
            get => RegistroModel.TenantDescripcion;
            set
            {
                RegistroModel.TenantDescripcion = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string AdminNombre
        {
            get => RegistroModel.AdminNombre;
            set
            {
                RegistroModel.AdminNombre = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string AdminApellido
        {
            get => RegistroModel.AdminApellido;
            set
            {
                RegistroModel.AdminApellido = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string AdminEmail
        {
            get => RegistroModel.AdminEmail;
            set
            {
                RegistroModel.AdminEmail = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string AdminPassword
        {
            get => RegistroModel.AdminPassword;
            set
            {
                RegistroModel.AdminPassword = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }

        public string AdminPasswordConfirm
        {
            get => RegistroModel.AdminPasswordConfirm;
            set
            {
                RegistroModel.AdminPasswordConfirm = value;
                OnPropertyChanged();
                ClearMessages();
            }
        }
    }
} 