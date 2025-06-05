using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace OCR.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PermisosController : ControllerBase
    {
        readonly IPermisoInteractor permisoInteractor;

        public PermisosController(IPermisoInteractor permisoInteractor)
        {
            this.permisoInteractor = permisoInteractor;
        }

        [HttpPost]
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult<PermisoModel>> CreatePermiso([FromBody] PermisoModel permisoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<IEnumerable<PermisoModel>> GetPermisos()
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<PermisoModel> GetPermisoById(int id)
        {
            try
            {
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
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<PermisoModel> GetPermisoByClave(string clave)
        {
            try
            {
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
        [Authorize(Policy = "AdminSistema")]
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
        [Authorize(Policy = "AdminSistema")]
        public async Task<ActionResult> DeletePermiso(int id)
        {
            try
            {
                await permisoInteractor.DeletePermiso(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al eliminar permiso: {ex.Message}");
            }
        }

        [HttpGet("rol/{rolId}")]
        [Authorize(Policy = "AdminTenant")]
        public ActionResult<IEnumerable<Permiso>> GetPermisosByRol(int rolId)
        {
            try
            {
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