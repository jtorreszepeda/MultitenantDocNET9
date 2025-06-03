using Microsoft.AspNetCore.Components.Authorization;
using OCR.ClientWASM.Services;
using System.Security.Claims;

namespace OCR.ClientWASM.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly IAuthService _authService;

        private string _userName = string.Empty;
        private string _tenantName = string.Empty;
        private bool _isAuthenticated = false;

        public HomeViewModel(
            AuthenticationStateProvider authenticationStateProvider,
            IAuthService authService)
        {
            _authenticationStateProvider = authenticationStateProvider;
            _authService = authService;
            LoadDashboardCards(); // Cargar las tarjetas inmediatamente
        }

        public string UserName
        {
            get => _userName;
            private set => SetProperty(ref _userName, value);
        }

        public string TenantName
        {
            get => _tenantName;
            private set => SetProperty(ref _tenantName, value);
        }

        public bool IsAuthenticated
        {
            get => _isAuthenticated;
            private set => SetProperty(ref _isAuthenticated, value);
        }

        public List<DashboardCard> DashboardCards { get; private set; } = new();

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;
                await LoadUserInfoAsync();
                LoadDashboardCards();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar la información: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadUserInfoAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated == true)
            {
                IsAuthenticated = true;
                UserName = authState.User.Identity.Name ?? "Usuario";
                TenantName = authState.User.FindFirst("tenant")?.Value ?? "Sin organización";
            }
            else
            {
                IsAuthenticated = false;
                UserName = string.Empty;
                TenantName = string.Empty;
            }
        }

        private void LoadDashboardCards()
        {
            DashboardCards = new List<DashboardCard>
            {
                new DashboardCard
                {
                    Title = "Procesar Documentos",
                    Description = "Sube y procesa documentos con OCR",
                    Icon = "fas fa-file-text",
                    Color = "primary",
                    Url = "/documentos"
                },
                new DashboardCard
                {
                    Title = "Gestión de Usuarios",
                    Description = "Administra usuarios del sistema",
                    Icon = "fas fa-users",
                    Color = "success",
                    Url = "/usuarios"
                },
                new DashboardCard
                {
                    Title = "Organizaciones",
                    Description = "Gestiona las organizaciones",
                    Icon = "fas fa-building",
                    Color = "info",
                    Url = "/tenants"
                },
                new DashboardCard
                {
                    Title = "Recursos",
                    Description = "Explora los recursos del sistema",
                    Icon = "fas fa-folder",
                    Color = "warning",
                    Url = "/recursos"
                }
            };
        }

        public async Task RefreshAsync()
        {
            await InitializeAsync();
        }
    }

    public class DashboardCard
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
} 