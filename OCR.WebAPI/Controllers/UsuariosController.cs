using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using Org.BouncyCastle.Asn1.Ocsp;
using OCR.Infrastucture.Services;
using OCR.WebAPI.Extensions;
using OCR.Domain.Interfaces;
using OCR.WebAPI.Mappers;
using Microsoft.AspNetCore.Authorization;

namespace OCR.WebAPI.Controllers
{
    [Authorize]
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
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<UsuarioModel>> CreateUsuario([FromBody] UsuarioModel usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Crear nueva entidad de usuario
                var usuario = new Usuario();
                
                // Usar el método específico para mapear con contraseña
                DtoToEntityMappingConfig.MapUsuarioWithPassword(passwordHasher, usuarioDto, usuario);

                // Extraer roles del DTO (Dictionary<int, string> -> List<int>)
                var roleIds = usuarioDto.Roles?.Keys.ToList() ?? new List<int>();

                // Obtener el tenant actual del contexto (usuario autenticado)
                var tenantIdActual = tenantContextService.CurrentTenantId ?? HttpContext.GetTenantIdFromClaims();

                // Si no hay tenant en el contexto, verificar si es un super admin creando usuario
                if (!tenantIdActual.HasValue)
                {
                    // Si no hay tenant y no se especificaron roles, asignar rol por defecto
                    if (!roleIds.Any())
                    {
                        // TODO: Obtener ID del rol "USUARIO_OPERADOR" desde configuración o base de datos
                        // Por ahora, dejar sin roles para que el admin los asigne manualmente
                    }
                }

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
        [Authorize(Policy = "AdminTenant")]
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<UsuarioModel> GetUsuarioById(int id)
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<UsuarioModel> GetUsuarioByEmail(string email)
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<IEnumerable<UsuarioModel>> GetUsuariosByTenant(int tenantId)
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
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
                
                await usuarioInteractor.UpdateUsuario(usuarioExistente);

                var usuarioResponse = usuarioExistente.Adapt<UsuarioModel>();
                return Ok(usuarioResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar usuario: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult> DeleteUsuario(int id)
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult> AsignarRol([FromBody] AsignacionRolRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult> RemoverRol([FromBody] AsignacionRolRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<List<RolModel>>> ObtenerRolesUsuario(int usuarioId)
        {
            try
            {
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
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> AsignarTenant([FromBody] AsignacionTenantRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> RemoverTenant([FromBody] AsignacionTenantRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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