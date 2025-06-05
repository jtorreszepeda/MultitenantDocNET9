using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using OCR.WebAPI.Extensions;

namespace OCR.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RecursosController : ControllerBase
    {
        readonly IRecursoInteractor recursoInteractor;
        readonly IAuthInteractor authInteractor;

        public RecursosController(IRecursoInteractor recursoInteractor, IAuthInteractor authInteractor)
        {
            this.recursoInteractor = recursoInteractor;
            this.authInteractor = authInteractor;
        }

        [HttpPost]
        public async Task<ActionResult<RecursoModel>> CreateRecurso([FromBody] RecursoModel recursoDto)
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "RECURSOS_CREAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para crear recursos");
                }

                var recurso = recursoDto.Adapt<Recurso>();
                await recursoInteractor.CreateRecurso(recurso);

                var recursoResponse = recurso.Adapt<RecursoModel>();
                return CreatedAtAction(nameof(GetRecursoById), new { id = recurso.Id }, recursoResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear recurso: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecursoModel>>> GetRecursos()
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "RECURSOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver recursos");
                }

                var recursos = recursoInteractor.GetRecursos();
                var recursosDto = recursos.Adapt<List<RecursoModel>>();
                return Ok(recursosDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener recursos: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecursoModel>> GetRecursoById(int id)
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "RECURSOS_LEER");
                if (!tienePermiso && !esSuperAdmin && !esAdminTenant)
                {
                    return Forbid("No tiene permisos para ver recursos");
                }

                var recurso = recursoInteractor.GetRecursoById(id);
                if (recurso == null)
                {
                    return NotFound($"Recurso con ID {id} no encontrado");
                }

                var recursoDto = recurso.Adapt<RecursoModel>();
                return Ok(recursoDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener recurso: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RecursoModel>> UpdateRecurso(int id, [FromBody] RecursoModel recursoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != recursoDto.Id)
                {
                    return BadRequest("El ID del recurso no coincide");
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "RECURSOS_EDITAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para editar recursos");
                }

                var recurso = recursoDto.Adapt<Recurso>();
                await recursoInteractor.UpdateRecurso(recurso);

                var recursoResponse = recurso.Adapt<RecursoModel>();
                return Ok(recursoResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar recurso: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRecurso(int id)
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
                var tienePermiso = await authInteractor.VerificarPermisoUsuario(usuarioId.Value, "RECURSOS_ELIMINAR");
                if (!tienePermiso && !esSuperAdmin)
                {
                    return Forbid("No tiene permisos para eliminar recursos");
                }

                await recursoInteractor.DeleteRecurso(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar recurso: {ex.Message}");
            }
        }
    }
}
