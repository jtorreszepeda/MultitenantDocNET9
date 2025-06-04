using System.Windows.Input;
using Microsoft.AspNetCore.Components;
using OCR.Shared.DTOs;
using OCR.ClientWASM.Services;

namespace OCR.ClientWASM.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;
        readonly NavigationManager _navigationManager;


        private LoginDto _loginModel = new();

        public LoginViewModel(IAuthService authService, NavigationManager navigationManager)
        {
            _authService = authService;
            _navigationManager = navigationManager;
            LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync, CanExecuteLogin);
        }

        public LoginDto LoginDto
        {
            get => _loginModel;
            set => SetProperty(ref _loginModel, value);
        }

        public string? ReturnUrl { get; set; }

        public ICommand LoginCommand { get; }

        private bool CanExecuteLogin()
        {
            return !IsBusy &&
                   !string.IsNullOrWhiteSpace(LoginDto.Email) &&
                   !string.IsNullOrWhiteSpace(LoginDto.Password);
        }

        private async Task ExecuteLoginAsync()
        {
            try
            {
                IsBusy = true;
                ClearMessages();

                var success = await _authService.LoginAsync(LoginDto);

                if (success)
                {
                    SuccessMessage = "¡Inicio de sesión exitoso! Redirigiendo...";

                    // Redirigir después de un breve delay
                    await Task.Delay(1500);

                    // Redirigir a la URL de retorno o al home
                    var redirectUrl = !string.IsNullOrEmpty(ReturnUrl) ? Uri.UnescapeDataString(ReturnUrl) : "/";
                    _navigationManager.NavigateTo(redirectUrl);
                }
                else
                {
                    ErrorMessage = "Credenciales inválidas. Verifique su email y contraseña.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error durante el inicio de sesión: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void OnEmailChanged(string email)
        {
            LoginDto.Email = email;
            OnPropertyChanged(nameof(LoginDto));
            ((AsyncRelayCommand)LoginCommand).NotifyCanExecuteChanged();
        }

        public void OnPasswordChanged(string password)
        {
            LoginDto.Password = password;
            OnPropertyChanged(nameof(LoginDto));
            ((AsyncRelayCommand)LoginCommand).NotifyCanExecuteChanged();
        }

        public override void ResetForm()
        {
            base.ResetForm();
            LoginDto = new LoginDto();
            OnPropertyChanged(nameof(LoginDto));
            ((AsyncRelayCommand)LoginCommand).NotifyCanExecuteChanged();
        }
    }

    // Implementación simple de ICommand para async
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return !_isExecuting && (_canExecute?.Invoke() ?? true);
        }

        public async void Execute(object? parameter)
        {
            if (CanExecute(parameter))
            {
                try
                {
                    _isExecuting = true;
                    NotifyCanExecuteChanged();
                    await _execute();
                }
                finally
                {
                    _isExecuting = false;
                    NotifyCanExecuteChanged();
                }
            }
        }

        public void NotifyCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}