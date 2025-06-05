using Microsoft.AspNetCore.Components.Authorization;
using OCR.ClientWASM.Services;
using System.Security.Claims;

namespace OCR.ClientWASM.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly IAuthService _authService;
        private readonly IAuthorizationServiceCustom _authorizationService;

        private string _userName = string.Empty;
        private string _tenantName = string.Empty;
        private bool _isAuthenticated = false;
        private List<string> _userRoles = new();
        private List<string> _userPermissions = new();
        private int? _tenantId = null;

        public HomeViewModel(
            AuthenticationStateProvider authenticationStateProvider,
            IAuthService authService,
            IAuthorizationServiceCustom authorizationService)
        {
            _authenticationStateProvider = authenticationStateProvider;
            _authService = authService;
            _authorizationService = authorizationService;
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

        public List<string> UserRoles
        {
            get => _userRoles;
            private set => SetProperty(ref _userRoles, value);
        }

        public List<string> UserPermissions
        {
            get => _userPermissions;
            private set => SetProperty(ref _userPermissions, value);
        }

        public int? TenantId
        {
            get => _tenantId;
            private set => SetProperty(ref _tenantId, value);
        }

        public string UserRolesDisplay => UserRoles.Any() ? string.Join(", ", UserRoles) : "Sin roles asignados";
        
        public string UserPermissionsDisplay => UserPermissions.Any() ? string.Join(", ", UserPermissions) : "Sin permisos asignados";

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
                
                // Obtener información del tenant desde el ID del JWT
                var tenantIdClaim = authState.User.FindFirst("tenant_id");
                if (tenantIdClaim != null && int.TryParse(tenantIdClaim.Value, out int tenantId))
                {
                    TenantId = tenantId;
                }

                // Obtener información del tenant desde el local storage
                var currentTenant = await _authService.GetCurrentTenantAsync();
                if (currentTenant != null)
                {
                    TenantName = currentTenant.Nombre;
                }
                else
                {
                    TenantName = "Organización no disponible";
                }

                // Obtener roles del usuario usando el servicio de autorización
                UserRoles = await _authorizationService.GetUserRolesAsync();

                // Obtener permisos del usuario usando el servicio de autorización
                UserPermissions = await _authorizationService.GetUserPermissionsAsync();
            }
            else
            {
                IsAuthenticated = false;
                UserName = string.Empty;
                TenantName = string.Empty;
                UserRoles = new List<string>();
                UserPermissions = new List<string>();
                TenantId = null;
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