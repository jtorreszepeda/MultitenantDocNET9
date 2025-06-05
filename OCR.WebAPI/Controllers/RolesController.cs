using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Infrastucture.Services;
using OCR.Shared.DTOs;
using OCR.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace OCR.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        readonly IRolInteractor rolInteractor;
        readonly ITenantContextService tenantContextService;
        readonly IAuthInteractor authInteractor;

        public RolesController(IRolInteractor rolInteractor, ITenantContextService tenantContextService, IAuthInteractor authInteractor)
        {
            this.rolInteractor = rolInteractor;
            this.tenantContextService = tenantContextService;
            this.authInteractor = authInteractor;
        }

        [HttpPost]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult<RolModel>> CreateRol([FromBody] RolModel rolDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var rol = rolDto.Adapt<Rol>();
                await rolInteractor.CreateRol(rol);

                var rolResponse = rol.Adapt<RolModel>();
                return CreatedAtAction(nameof(GetRolById), new { id = rol.Id }, rolResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear rol: {ex.Message}");
            }
        }

        [HttpGet]
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<IEnumerable<RolModel>> GetRoles()
        {
            try
            {
                var roles = rolInteractor.GetRoles();
                var rolesDto = roles.Adapt<List<RolModel>>();
                return Ok(rolesDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener roles: {ex.Message}");
            }
        }

        [HttpGet("available")]
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<IEnumerable<RolModel>>> GetAvailableRoles()
        {
            try
            {
                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                var tenantIdActual = tenantContextService.CurrentTenantId ?? HttpContext.GetTenantIdFromClaims();

                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener todos los roles del sistema
                var todosLosRoles = rolInteractor.GetRoles().ToList();

                // Obtener los roles y permisos del usuario actual
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var permisosUsuario = await authInteractor.ObtenerPermisosUsuario(usuarioId.Value);

                // Aplicar filtros de seguridad multitenant y basado en roles
                var rolesDisponibles = await FiltrarRolesPorContextoSeguridad(
                    todosLosRoles, 
                    rolesUsuario, 
                    permisosUsuario, 
                    tenantIdActual, 
                    usuarioId.Value
                );

                var rolesDto = rolesDisponibles.Adapt<List<RolModel>>();
                return Ok(rolesDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener roles disponibles: {ex.Message}");
            }
        }

        /// <summary>
        /// Aplica filtros de seguridad multitenant y basado en roles según las mejores prácticas
        /// </summary>
        private async Task<List<Rol>> FiltrarRolesPorContextoSeguridad(
            List<Rol> todosLosRoles, 
            List<Rol> rolesUsuario, 
            List<Permiso> permisosUsuario, 
            int? tenantIdActual, 
            int usuarioId)
        {
            var rolesFiltrados = new List<Rol>();

            // 1. SUPERADMIN - Acceso total pero con restricciones de asignación
            if (EsSuperAdmin(rolesUsuario))
            {
                // SuperAdmin puede ver todos los roles excepto asignar SUPERADMIN a otros
                rolesFiltrados = todosLosRoles.Where(r => r.Clave != "SUPERADMIN").ToList();
            }
            // 2. ADMIN_TENANT - Roles limitados al contexto del tenant
            else if (EsAdminTenant(rolesUsuario) && tenantIdActual.HasValue)
            {
                // Admin de tenant puede asignar roles operativos dentro de su tenant
                var rolesPermitidosAdminTenant = new[] { "USUARIO_OPERADOR", "USUARIO_CONSULTA", "INVITADO" };
                rolesFiltrados = todosLosRoles
                    .Where(r => rolesPermitidosAdminTenant.Contains(r.Clave))
                    .ToList();

                // Verificar que el usuario esté en el tenant correcto
                var usuarioEnTenant = await authInteractor.VerificarUsuarioEnTenant(usuarioId, tenantIdActual.Value);
                if (!usuarioEnTenant)
                {
                    return new List<Rol>(); // No devolver roles si no está en el tenant
                }
            }
            // 3. USUARIOS OPERATIVOS - Sin permisos de asignación de roles
            else if (TienePermiso(permisosUsuario, "USUARIOS_ASIGNAR_ROLES"))
            {
                // Solo pueden asignar roles de nivel inferior si tienen el permiso específico
                var rolesPermitidosOperativos = new[] { "USUARIO_CONSULTA", "INVITADO" };
                rolesFiltrados = todosLosRoles
                    .Where(r => rolesPermitidosOperativos.Contains(r.Clave))
                    .ToList();
            }
            // 4. USUARIOS SIN PERMISOS - Sin acceso a asignación de roles
            else
            {
                // Usuarios sin permisos específicos no pueden asignar roles
                return new List<Rol>();
            }

            // 5. Filtrado adicional por jerarquía de roles (principio de menor privilegio)
            rolesFiltrados = FiltrarPorJerarquiaRoles(rolesFiltrados, rolesUsuario);

            // 6. Filtrado final por contexto multitenant (si aplica)
            if (tenantIdActual.HasValue && !EsSuperAdmin(rolesUsuario))
            {
                // Aplicar filtros adicionales específicos del tenant si es necesario
                // Por ejemplo, verificar configuraciones específicas del tenant
                rolesFiltrados = await FiltrarPorConfiguracionTenant(rolesFiltrados, tenantIdActual.Value);
            }

            return rolesFiltrados;
        }

        /// <summary>
        /// Verifica si el usuario es SuperAdmin
        /// </summary>
        private bool EsSuperAdmin(List<Rol> rolesUsuario)
        {
            return rolesUsuario.Any(r => r.Clave == "SUPERADMIN");
        }

        /// <summary>
        /// Verifica si el usuario es Admin de Tenant
        /// </summary>
        private bool EsAdminTenant(List<Rol> rolesUsuario)
        {
            return rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");
        }

        /// <summary>
        /// Verifica si el usuario tiene un permiso específico
        /// </summary>
        private bool TienePermiso(List<Permiso> permisosUsuario, string clavePermiso)
        {
            return permisosUsuario.Any(p => p.Clave == clavePermiso);
        }

        /// <summary>
        /// Aplica filtrado por jerarquía de roles (principio de menor privilegio)
        /// Un usuario no puede asignar roles superiores a los que él posee
        /// </summary>
        private List<Rol> FiltrarPorJerarquiaRoles(List<Rol> rolesCandidatos, List<Rol> rolesUsuario)
        {
            // Definir jerarquía de roles (de mayor a menor privilegio)
            var jerarquiaRoles = new Dictionary<string, int>
            {
                { "SUPERADMIN", 1 },
                { "ADMIN_TENANT", 2 },
                { "USUARIO_OPERADOR", 3 },
                { "USUARIO_CONSULTA", 4 },
                { "INVITADO", 5 }
            };

            // Obtener el nivel más alto del usuario actual
            var nivelMaxUsuario = rolesUsuario
                .Where(r => jerarquiaRoles.ContainsKey(r.Clave))
                .Select(r => jerarquiaRoles[r.Clave])
                .DefaultIfEmpty(int.MaxValue)
                .Min();

            // Filtrar roles que el usuario puede asignar (nivel igual o inferior)
            return rolesCandidatos
                .Where(r => jerarquiaRoles.ContainsKey(r.Clave) && jerarquiaRoles[r.Clave] > nivelMaxUsuario)
                .ToList();
        }

        /// <summary>
        /// Aplica filtros específicos del tenant (configuraciones personalizadas)
        /// </summary>
        private async Task<List<Rol>> FiltrarPorConfiguracionTenant(List<Rol> rolesCandidatos, int tenantId)
        {
            // Aquí se pueden implementar filtros específicos del tenant
            // Por ejemplo, verificar si el tenant tiene habilitados ciertos roles
            // o aplicar configuraciones personalizadas de seguridad

            // Por ahora, devolver todos los roles candidatos
            // Esta funcionalidad se puede extender según necesidades específicas del negocio
            return rolesCandidatos;
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<RolModel> GetRolById(int id)
        {
            try
            {
                var rol = rolInteractor.GetRolById(id);
                if (rol == null)
                {
                    return NotFound($"Rol con ID {id} no encontrado");
                }

                var rolDto = rol.Adapt<RolModel>();
                return Ok(rolDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener rol: {ex.Message}");
            }
        }

        [HttpGet("clave/{clave}")]
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<RolModel> GetRolByClave(string clave)
        {
            try
            {
                var rol = rolInteractor.GetRolByClave(clave);
                if (rol == null)
                {
                    return NotFound($"Rol con clave {clave} no encontrado");
                }

                var rolDto = rol.Adapt<RolModel>();
                return Ok(rolDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener rol: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult<RolModel>> UpdateRol(int id, [FromBody] RolModel rolDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != rolDto.Id)
                {
                    return BadRequest("El ID del rol no coincide");
                }

                var rol = rolDto.Adapt<Rol>();
                await rolInteractor.UpdateRol(rol);

                var rolResponse = rol.Adapt<RolModel>();
                return Ok(rolResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar rol: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> DeleteRol(int id)
        {
            try
            {
                await rolInteractor.DeleteRol(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar rol: {ex.Message}");
            }
        }

        [HttpGet("{rolId}/permisos")]
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<List<PermisoModel>>> ObtenerPermisosRol(int rolId)
        {
            try
            {
                var permisos = await rolInteractor.ObtenerPermisosRol(rolId);
                var permisosDto = permisos.Adapt<List<PermisoModel>>();
                return Ok(permisosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener permisos del rol: {ex.Message}");
            }
        }

        [HttpPost("asignar-permiso")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> AsignarPermiso([FromBody] int rolId, int permisoId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await rolInteractor.AsignarPermiso(rolId, permisoId);
                return Ok("Permiso asignado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al asignar permiso: {ex.Message}");
            }
        }

        [HttpPost("remover-permiso")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> RemoverPermiso([FromBody] int rolId, int permisoId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await rolInteractor.RemoverPermiso(rolId, permisoId);
                return Ok("Permiso removido exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al remover permiso: {ex.Message}");
            }
        }
    }
}