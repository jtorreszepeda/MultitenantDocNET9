using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using OCR.WebAPI.Extensions;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermisosController : ControllerBase
    {
        readonly IPermisoInteractor permisoInteractor;
        readonly IAuthInteractor authInteractor;

        public PermisosController(IPermisoInteractor permisoInteractor, IAuthInteractor authInteractor)
        {
            this.permisoInteractor = permisoInteractor;
            this.authInteractor = authInteractor;
        }

        [HttpPost]
        public async Task<ActionResult<PermisoModel>> CreatePermiso([FromBody] PermisoModel permisoDto)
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_CREAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para crear permisos");
                }

                var permiso = permisoDto.Adapt<Permiso>();
                await permisoInteractor.CreatePermiso(permiso);

                var permisoResponse = permiso.Adapt<PermisoModel>();
                return CreatedAtAction(nameof(GetPermisoById), new { id = permiso.Id }, permisoResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear permiso: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PermisoModel>>> GetPermisos()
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
                var esAdminTenant = rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver permisos");
                }

                var permisos = permisoInteractor.GetPermisos();
                var permisosDto = permisos.Adapt<List<PermisoModel>>();
                return Ok(permisosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener permisos: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PermisoModel>> GetPermisoById(int id)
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
                var esAdminTenant = rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver permisos");
                }

                var permiso = permisoInteractor.GetPermisoById(id);
                if (permiso == null)
                {
                    return NotFound($"Permiso con ID {id} no encontrado");
                }

                var permisoDto = permiso.Adapt<PermisoModel>();
                return Ok(permisoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener permiso: {ex.Message}");
            }
        }

        [HttpGet("clave/{clave}")]
        public async Task<ActionResult<PermisoModel>> GetPermisoByClave(string clave)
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
                var esAdminTenant = rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver permisos");
                }

                var permiso = permisoInteractor.GetPermisoByClave(clave);
                if (permiso == null)
                {
                    return NotFound($"Permiso con clave {clave} no encontrado");
                }

                var permisoDto = permiso.Adapt<PermisoModel>();
                return Ok(permisoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener permiso: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PermisoModel>> UpdatePermiso(int id, [FromBody] PermisoModel permisoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != permisoDto.Id)
                {
                    return BadRequest("El ID del permiso no coincide");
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_EDITAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para editar permisos");
                }

                var permiso = permisoDto.Adapt<Permiso>();
                await permisoInteractor.UpdatePermiso(permiso);

                var permisoResponse = permiso.Adapt<PermisoModel>();
                return Ok(permisoResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar permiso: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePermiso(int id)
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_ELIMINAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para eliminar permisos");
                }

                await permisoInteractor.DeletePermiso(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar permiso: {ex.Message}");
            }
        }

        [HttpGet("rol/{rolId}")]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisosByRol(int rolId)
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
                var esAdminTenant = rolesUsuario.Any(r => r.Clave == "ADMIN_TENANT");

                // Verificar permisos
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "PERMISOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver permisos de roles");
                }

                var permisos = permisoInteractor.GetPermisosByRol(rolId);
                return Ok(permisos);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener permisos del rol: {ex.Message}");
            }
        }
    }
}