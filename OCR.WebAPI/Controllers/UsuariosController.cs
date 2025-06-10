using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.Services;
using OCR.Shared.DTOs;
using OCR.WebAPI.Extensions;
using OCR.WebAPI.Mappers;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        readonly IUsuarioInteractor usuarioInteractor;
        readonly IAuthInteractor authInteractor;
        readonly ITenantContextService tenantContextService;
        readonly IPasswordHasher passwordHasher;

        public UsuariosController(
            IUsuarioInteractor usuarioInteractor,
            IAuthInteractor authInteractor,
            ITenantContextService tenantContextService,
            IPasswordHasher passwordHasher)
        {
            this.usuarioInteractor = usuarioInteractor;
            this.authInteractor = authInteractor;
            this.tenantContextService = tenantContextService;
            this.passwordHasher = passwordHasher;
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioModel>> CreateUsuario([FromBody] UsuarioModel usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_CREAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para crear usuarios");
                }

                // Crear nueva entidad de usuario
                var usuario = new Usuario();

                // Usar el método específico para mapear con contraseña
                DtoToEntityMappingConfig.MapUsuarioWithPassword(passwordHasher, usuarioDto, usuario);

                // Extraer roles del DTO (Dictionary<int, string> -> List<int>)
                var roleIds = usuarioDto.Roles?.Keys.ToList() ?? new List<int>();

                // Obtener el tenant actual del contexto (usuario autenticado)
                var tenantIdActual = tenantContextService.CurrentTenantId ?? HttpContext.GetTenantIdFromClaims();

                // Crear usuario con roles y tenant
                var usuarioCreado = await usuarioInteractor.CreateUsuarioConRolesYTenant(
                    usuario,
                    roleIds,
                    tenantIdActual
                );

                // Devolver respuesta mapeada
                var usuarioResponse = usuarioCreado.Adapt<UsuarioModel>();
                return CreatedAtAction(nameof(GetUsuarioById), new { id = usuarioCreado.Id }, usuarioResponse);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"Error de validación: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear usuario: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioModel>>> GetUsuariosByTenantActivo()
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_LEER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para ver usuarios");
                }

                // Obtener el tenant actual del contexto (usuario autenticado)
                var tenantIdActual = tenantContextService.CurrentTenantId ?? HttpContext.GetTenantIdFromClaims();

                if (!tenantIdActual.HasValue && !esSuperAdmin)
                {
                    return BadRequest("No se puede determinar el tenant activo. Usuario no autenticado o sin tenant asignado.");
                }

                IEnumerable<Usuario> usuarios;

                if (esSuperAdmin)
                {
                    // SUPERADMIN puede ver todos los usuarios del sistema
                    usuarios = usuarioInteractor.GetAllUsuarios();
                }
                else
                {
                    // ADMIN_TENANT y otros usuarios solo pueden ver usuarios de su tenant
                    usuarios = usuarioInteractor.GetUsuariosByTenant(tenantIdActual.Value);
                }

                var usuariosDto = usuarios.Adapt<List<UsuarioModel>>();
                return Ok(usuariosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener usuarios del tenant activo: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioModel>> GetUsuarioById(int id)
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_LEER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para ver usuarios");
                }

                var usuario = usuarioInteractor.GetUsuarioById(id);
                if (usuario == null)
                {
                    return NotFound($"Usuario con ID {id} no encontrado");
                }

                var usuarioDto = usuario.Adapt<UsuarioModel>();
                return Ok(usuarioDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener usuario: {ex.Message}");
            }
        }

        [HttpGet("email/{email}")]
        public async Task<ActionResult<UsuarioModel>> GetUsuarioByEmail(string email)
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_LEER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para ver usuarios");
                }

                var usuario = usuarioInteractor.GetUsuarioByEmail(email);
                if (usuario == null)
                {
                    return NotFound($"Usuario con email {email} no encontrado");
                }

                var usuarioDto = usuario.Adapt<UsuarioModel>();
                return Ok(usuarioDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener usuario: {ex.Message}");
            }
        }

        [HttpGet("tenant/{tenantId}")]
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_LEER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para ver usuarios");
                }

                var usuarios = usuarioInteractor.GetUsuariosByTenant(tenantId);
                var usuariosDto = usuarios.Adapt<List<UsuarioModel>>();
                return Ok(usuariosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener usuarios del tenant: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioModel>> UpdateUsuario(int id, [FromBody] UsuarioModel usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != usuarioDto.Id)
                {
                    return BadRequest("El ID del usuario no coincide");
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

                // Verificar permisos básicos
                var tienePermisoEditar = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_EDITAR");
                if (!tienePermisoEditar && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para editar usuarios");
                }

                // Verificar permisos para gestión de roles si se están actualizando
                if (usuarioDto.RolesIds != null && usuarioDto.RolesIds.Any())
                {
                    var tienePermisoRoles = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_ASIGNAR_ROLES");
                    if (!tienePermisoRoles && !esSuperAdmin)
                    {
                        return Forbid("No tiene permisos para gestionar roles de usuarios");
                    }
                }

                // Obtener el usuario existente
                var usuarioExistente = usuarioInteractor.GetUsuarioById(id);
                if (usuarioExistente == null)
                {
                    return NotFound($"Usuario con ID {id} no encontrado");
                }

                // Actualizar solo los campos editables
                usuarioExistente.Nombre = usuarioDto.Nombre;
                usuarioExistente.Apellido = usuarioDto.Apellido;
                usuarioExistente.Email = usuarioDto.Email;
                usuarioExistente.Activo = usuarioDto.Activo;
                usuarioExistente.FechaModificacion = DateTime.UtcNow;

                // Solo actualizar contraseña si se proporciona
                if (!string.IsNullOrWhiteSpace(usuarioDto.Password))
                {
                    var (hash, salt) = passwordHasher.HashPassword(usuarioDto.Password);
                    usuarioExistente.PasswordHash = hash;
                    usuarioExistente.PasswordSalt = salt;
                }

                // Decidir si usar actualización con roles o sin roles
                if (usuarioDto.RolesIds != null && usuarioDto.RolesIds.Any())
                {
                    // Actualización con roles integrada
                    await usuarioInteractor.UpdateUsuarioConRoles(usuarioExistente, usuarioDto.RolesIds);
                }
                else
                {
                    // Actualización solo de datos básicos del usuario
                    await usuarioInteractor.UpdateUsuario(usuarioExistente);
                }

                // Obtener el usuario actualizado con roles para la respuesta
                var usuarioActualizado = usuarioInteractor.GetUsuarioById(id);
                var usuarioResponse = usuarioActualizado.Adapt<UsuarioModel>();
                return Ok(usuarioResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar usuario: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUsuario(int id)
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_ELIMINAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para eliminar usuarios");
                }

                await usuarioInteractor.DeleteUsuario(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar usuario: {ex.Message}");
            }
        }

        // Gestión de roles
        [HttpPost("asignar-rol")]
        public async Task<ActionResult> AsignarRol([FromBody] AsignacionRolRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_ASIGNAR_ROLES");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para asignar roles");
                }

                await usuarioInteractor.AsignarRol(request.UsuarioId, request.RolId);
                return Ok("Rol asignado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al asignar rol: {ex.Message}");
            }
        }

        [HttpPost("remover-rol")]
        public async Task<ActionResult> RemoverRol([FromBody] AsignacionRolRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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

                // Verificar permisos (usar el mismo permiso que para asignar roles)
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "USUARIOS_ASIGNAR_ROLES");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para gestionar roles de usuarios");
                }

                await usuarioInteractor.RemoverRol(request.UsuarioId, request.RolId);
                return Ok("Rol removido exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al remover rol: {ex.Message}");
            }
        }

        [HttpGet("roles/{usuarioId}")]
        public async Task<ActionResult<List<RolModel>>> ObtenerRolesUsuario(int usuarioId)
        {
            try
            {
                // Obtener información del usuario actual
                var currentUserId = HttpContext.GetUserId();

                if (!currentUserId.HasValue)
                {
                    return Unauthorized("Usuario no autenticado");
                }

                // Obtener roles del usuario
                var rolesUsuario = await authInteractor.ObtenerRolesUsuario(currentUserId.Value);
                var esSuperAdmin = rolesUsuario.Any(r => r.Clave == "SUPERADMIN");

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(currentUserId.Value, "USUARIOS_LEER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para ver roles de usuarios");
                }

                var roles = await usuarioInteractor.ObtenerRolesUsuario(usuarioId);
                var rolesDto = roles.Adapt<List<RolModel>>();
                return Ok(rolesDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener roles del usuario: {ex.Message}");
            }
        }

        // Gestión de tenants
        [HttpPost("asignar-tenant")]
        public async Task<ActionResult> AsignarTenant([FromBody] AsignacionTenantRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "TENANTS_ASIGNAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para asignar tenants");
                }

                await usuarioInteractor.AsignarTenant(request.UsuarioId, request.TenantId);
                return Ok("Tenant asignado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al asignar tenant: {ex.Message}");
            }
        }

        [HttpPost("remover-tenant")]
        public async Task<ActionResult> RemoverTenant([FromBody] AsignacionTenantRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "TENANTS_REMOVER");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para remover tenants");
                }

                await usuarioInteractor.RemoverTenant(request.UsuarioId, request.TenantId);
                return Ok("Tenant removido exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al remover tenant: {ex.Message}");
            }
        }
    }

    // Modelos de request para mejor estructura de datos
    public class AsignacionRolRequest
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
    }

    public class AsignacionTenantRequest
    {
        public int UsuarioId { get; set; }
        public int TenantId { get; set; }
    }
}