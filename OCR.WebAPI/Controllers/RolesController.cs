using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using Org.BouncyCastle.Asn1.Ocsp;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        readonly IRolInteractor rolInteractor;

        public RolesController(IRolInteractor rolInteractor)
        {
            this.rolInteractor = rolInteractor;
        }

        [HttpPost]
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
        public ActionResult<IEnumerable<RolModel>> GetAvailableRoles()
        {
            try
            {
                // Por ahora devolver todos los roles excepto SUPERADMIN
                // En el futuro se puede filtrar según el contexto del tenant y permisos del usuario
                var roles = rolInteractor.GetRoles()
                    .Where(r => r.Clave != "SUPERADMIN") // Evitar que usuarios normales asignen SUPERADMIN
                    .ToList();
                
                var rolesDto = roles.Adapt<List<RolModel>>();
                return Ok(rolesDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener roles disponibles: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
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