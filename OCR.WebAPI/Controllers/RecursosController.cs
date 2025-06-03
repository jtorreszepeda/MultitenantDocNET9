using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecursosController : ControllerBase
    {
        readonly IRecursoInteractor recursoInteractor;

        public RecursosController(IRecursoInteractor recursoInteractor)
        {
            this.recursoInteractor = recursoInteractor;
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
        public ActionResult<IEnumerable<RecursoModel>> GetRecursos()
        {
            try
            {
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
        public ActionResult<RecursoModel> GetRecursoById(int id)
        {
            try
            {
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
