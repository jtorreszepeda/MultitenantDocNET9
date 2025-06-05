using Microsoft.AspNetCore.Components;
using OCR.ClientWASM.Services;
using OCR.Shared.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OCR.ClientWASM.ViewModels
{
    public class RolEditViewModel : BaseViewModel
    {
        private readonly IRolService _rolService;
        private readonly IPermisoService _permisoService;
        private readonly NavigationManager _navigation;

        public RolEditViewModel(IRolService rolService, IPermisoService permisoService, NavigationManager navigation)
        {
            _rolService = rolService;
            _permisoService = permisoService;
            _navigation = navigation;
            Rol = new RolModel();
            PermisosAsignados = new List<PermisoModel>();
            TodosLosPermisos = new List<PermisoModel>();
        }

        [Required(ErrorMessage = "El rol es requerido")]
        public RolModel Rol { get; set; }

        public int RolId { get; set; }

        // Propiedades para gestión de permisos
        public List<PermisoModel> PermisosAsignados { get; set; }
        public List<PermisoModel> TodosLosPermisos { get; set; }

        // Estados para la gestión de permisos
        private bool _isUpdatingPermissions;
        public bool IsUpdatingPermissions
        {
            get => _isUpdatingPermissions;
            set => SetProperty(ref _isUpdatingPermissions, value);
        }

        public async Task LoadRoleAsync(int rolId)
        {
            try
            {
                IsBusy = true;
                ClearMessages();
                RolId = rolId;

                // Cargar rol básico
                var rol = await _rolService.GetByIdAsync(rolId);
                if (rol != null)
                {
                    Rol = rol;
                    OnPropertyChanged(nameof(Rol));

                    // Cargar permisos del rol y todos los permisos disponibles
                    await LoadPermissionsAsync();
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

        private async Task LoadPermissionsAsync()
        {
            try
            {
                // Cargar todos los permisos disponibles
                TodosLosPermisos = await _permisoService.GetAllAsync();
                OnPropertyChanged(nameof(TodosLosPermisos));

                // Cargar permisos asignados al rol
                PermisosAsignados = await _rolService.GetPermisosRolAsync(RolId);
                OnPropertyChanged(nameof(PermisosAsignados));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar permisos: {ex.Message}";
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

        public async Task TogglePermisoAsync(PermisoModel permiso)
        {
            try
            {
                IsUpdatingPermissions = true;
                ClearMessages();

                var tienePermiso = RolTienePermiso(permiso.Id);

                if (tienePermiso)
                {
                    // Remover permiso
                    var resultado = await _rolService.RemoverPermisoAsync(RolId, permiso.Id);
                    if (resultado)
                    {
                        PermisosAsignados = PermisosAsignados.Where(p => p.Id != permiso.Id).ToList();
                        SuccessMessage = $"Permiso '{permiso.Nombre}' removido exitosamente";
                    }
                    else
                    {
                        ErrorMessage = $"Error al remover el permiso '{permiso.Nombre}'";
                    }
                }
                else
                {
                    // Asignar permiso
                    var resultado = await _rolService.AsignarPermisoAsync(RolId, permiso.Id);
                    if (resultado)
                    {
                        PermisosAsignados.Add(permiso);
                        SuccessMessage = $"Permiso '{permiso.Nombre}' asignado exitosamente";
                    }
                    else
                    {
                        ErrorMessage = $"Error al asignar el permiso '{permiso.Nombre}'";
                    }
                }

                OnPropertyChanged(nameof(PermisosAsignados));

                // Limpiar mensaje después de un delay
                await Task.Delay(2000);
                ClearMessages();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al gestionar permiso: {ex.Message}";
            }
            finally
            {
                IsUpdatingPermissions = false;
            }
        }

        public bool RolTienePermiso(int permisoId)
        {
            return PermisosAsignados.Any(p => p.Id == permisoId);
        }

        // Métodos para agrupar permisos por categoría (para mejor UX)
        public IEnumerable<IGrouping<string, PermisoModel>> PermisosAgrupadosPorCategoria
        {
            get
            {
                return TodosLosPermisos
                    .GroupBy(p => p.Clave.Split('_')[0]) // Agrupa por la primera parte de la clave (ej: USUARIOS, ROLES, etc.)
                    .OrderBy(g => g.Key);
            }
        }

        public string GetCategoriaDisplayName(string categoria)
        {
            return categoria switch
            {
                "USUARIOS" => "Gestión de Usuarios",
                "ROLES" => "Gestión de Roles",
                "PERMISOS" => "Gestión de Permisos",
                "TENANTS" => "Gestión de Tenants",
                "RECURSOS" => "Gestión de Recursos/OCR",
                "REPORTES" => "Reportes y Análisis",
                _ => categoria
            };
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
            PermisosAsignados = new List<PermisoModel>();
            TodosLosPermisos = new List<PermisoModel>();
            OnPropertyChanged(nameof(Rol));
            OnPropertyChanged(nameof(PermisosAsignados));
            OnPropertyChanged(nameof(TodosLosPermisos));
        }
    }
} 