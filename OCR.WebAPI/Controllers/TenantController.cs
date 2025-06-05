using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using OCR.Infrastucture.Services;
using OCR.WebAPI.Extensions;

namespace OCR.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TenantController : ControllerBase
    {
        readonly ITenantInteractor itenantInteractor;
        readonly IAuthInteractor authInteractor;
        readonly ITenantContextService tenantContextService;

        public TenantController(
            ITenantInteractor tenantInteractor, 
            IAuthInteractor authInteractor,
            ITenantContextService tenantContextService)
        {
            itenantInteractor = tenantInteractor;
            this.authInteractor = authInteractor;
            this.tenantContextService = tenantContextService;
        }

        [HttpPost]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult<TenantModel>> CreateTenant([FromBody] TenantModel tenantDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var tenant = tenantDto.Adapt<Tenant>();
                await itenantInteractor.CreateTenant(tenant);

                var tenantResponse = tenant.Adapt<TenantModel>();
                return CreatedAtAction(nameof(GetTenantById), new { id = tenant.Id }, tenantResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear tenant: {ex.Message}");
            }
        }

        [HttpPost("registro")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult<TenantModel>> RegistrarTenantConAdmin([FromBody] TenantRegistroModel request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (request.AdminPassword != request.AdminPasswordConfirm)
                {
                    return BadRequest("Las contraseñas no coinciden");
                }

                var tenant = await itenantInteractor.RegistrarTenantConAdmin(
                    request.TenantNombre,
                    request.TenantClave,
                    request.TenantDescripcion,
                    request.AdminNombre,
                    request.AdminApellido,
                    request.AdminEmail,
                    request.AdminPassword
                );

                var tenantResponse = tenant.Adapt<TenantModel>();
                return CreatedAtAction(nameof(GetTenantById), new { id = tenant.Id }, tenantResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al registrar tenant: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TenantModel>>> GetTenants()
        {
            try
            {
                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                
                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                IEnumerable<Tenant> tenants;

                if (esSuperAdmin)
                {
                    // Solo SUPERADMIN puede ver todos los tenants
                    tenants = itenantInteractor.GetTenants();
                }
                else
                {
                    // Usuarios normales y ADMIN_TENANT solo pueden ver sus propios tenants
                    var tenantsUsuario = await authInteractor.ObtenerTenantsUsuario(usuarioId.Value);
                    tenants = tenantsUsuario;
                }

                var tenantsDto = tenants.Adapt<List<TenantModel>>();
                return Ok(tenantsDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenants: {ex.Message}");
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<TenantModel>>> GetActiveTenants()
        {
            try
            {
                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                
                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                IEnumerable<Tenant> tenants;

                if (esSuperAdmin)
                {
                    // Solo SUPERADMIN puede ver todos los tenants activos
                    tenants = itenantInteractor.GetActiveTenants();
                }
                else
                {
                    // Usuarios normales solo pueden ver sus propios tenants activos
                    var tenantsUsuario = await authInteractor.ObtenerTenantsUsuario(usuarioId.Value);
                    tenants = tenantsUsuario.Where(t => t.Activo);
                }

                var tenantsDto = tenants.Adapt<List<TenantModel>>();
                return Ok(tenantsDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenants activos: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TenantModel>> GetTenantById(int id)
        {
            try
            {
                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                
                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                // Verificar autorización
                if (!esSuperAdmin)
                {
                    // Verificar que el usuario pertenece al tenant que quiere consultar
                    var usuarioEnTenant = await authInteractor.VerificarUsuarioEnTenant(usuarioId.Value, id);
                    if (!usuarioEnTenant)
                    {
                        return Forbid("No tiene permisos para acceder a este tenant");
                    }
                }

                var tenant = itenantInteractor.GetTenantById(id);
                if (tenant == null)
                {
                    return NotFound($"Tenant con ID {id} no encontrado");
                }

                var tenantDto = tenant.Adapt<TenantModel>();
                return Ok(tenantDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenant: {ex.Message}");
            }
        }

        [HttpGet("clave/{clave}")]
        public ActionResult<TenantModel> GetTenantByClave(string clave)
        {
            try
            {
                var tenant = itenantInteractor.GetTenantByClave(clave);
                if (tenant == null)
                {
                    return NotFound($"Tenant con clave {clave} no encontrado");
                }

                var tenantDto = tenant.Adapt<TenantModel>();
                return Ok(tenantDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenant: {ex.Message}");
            }
        }

        [HttpGet("nombre/{nombre}")]
        public ActionResult<TenantModel> GetTenantByNombre(string nombre)
        {
            try
            {
                var tenant = itenantInteractor.GetTenantByNombre(nombre);
                if (tenant == null)
                {
                    return NotFound($"Tenant con nombre {nombre} no encontrado");
                }

                var tenantDto = tenant.Adapt<TenantModel>();
                return Ok(tenantDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenant: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TenantModel>> UpdateTenant(int id, [FromBody] TenantModel tenantDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != tenantDto.Id)
                {
                    return BadRequest("El ID del tenant no coincide");
                }

                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                
                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                // Verificar autorización
                if (!esSuperAdmin)
                {
                    // Verificar que el usuario pertenece al tenant que quiere actualizar
                    var usuarioEnTenant = await authInteractor.VerificarUsuarioEnTenant(usuarioId.Value, id);
                    if (!usuarioEnTenant)
                    {
                        return Forbid("No tiene permisos para actualizar este tenant");
                    }

                    // ADMIN_TENANT puede actualizar solo ciertos campos de su propio tenant
                    var esAdminTenant = rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");
                    if (!esAdminTenant)
                    {
                        return Forbid("No tiene permisos para actualizar tenants");
                    }
                }

                var tenant = tenantDto.Adapt<Tenant>();
                await itenantInteractor.UpdateTenant(tenant);

                var tenantResponse = tenant.Adapt<TenantModel>();
                return Ok(tenantResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar tenant: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> DeleteTenant(int id)
        {
            try
            {
                await itenantInteractor.DeleteTenant(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar tenant: {ex.Message}");
            }
        }

        [HttpGet("{tenantId}/usuarios")]
        public async Task<ActionResult<IEnumerable<UsuarioModel>>> GetUsuariosByTenant(int tenantId)
        {
            try
            {
                // Obtener información del usuario actual
                var usuarioId = HttpContext.GetUserId();
                
                if (!usuarioId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(usuarioId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                // Verificar autorización
                if (!esSuperAdmin)
                {
                    // Verificar que el usuario pertenece al tenant que quiere consultar
                    var usuarioEnTenant = await authInteractor.VerificarUsuarioEnTenant(usuarioId.Value, tenantId);
                    if (!usuarioEnTenant)
                    {
                        return Forbid("No tiene permisos para acceder a los usuarios de este tenant");
                    }

                    // Verificar que tiene permisos para ver usuarios
                    var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_LEER");
                    if (!tienePermiso)
                    {
                        return Forbid("No tiene permisos para ver usuarios");
                    }
                }

                var usuarios = itenantInteractor.GetUsuariosByTenant(tenantId);
                var usuariosDto = usuarios.Adapt<List<UsuarioModel>>();
                return Ok(usuariosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener usuarios del tenant: {ex.Message}");
            }
        }

        [HttpGet("{tenantId}/verificar-activo")]
        public async Task<ActionResult<bool>> VerificarTenantActivo(int tenantId)
        {
            try
            {
                var esActivo = await itenantInteractor.VerificarTenantActivo(tenantId);
                return Ok(esActivo);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al verificar tenant activo: {ex.Message}");
            }
        }
    }
}
