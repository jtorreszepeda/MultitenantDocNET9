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
    public class UsuariosController : ControllerBase
    {
        readonly IUsuarioInteractor usuarioInteractor;

        public UsuariosController(IUsuarioInteractor usuarioInteractor)
        {
            this.usuarioInteractor = usuarioInteractor;
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioModel>> CreateUsuario([FromBody] UsuarioRegistroModel usuarioDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var usuario = usuarioDto.Adapt<Usuario>();
                await usuarioInteractor.CreateUsuario(usuario);

                var usuarioResponse = usuario.Adapt<UsuarioModel>();
                return CreatedAtAction(nameof(GetUsuarioById), new { id = usuario.Id }, usuarioResponse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear usuario: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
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

                var usuario = usuarioDto.Adapt<Usuario>();
                await usuarioInteractor.UpdateUsuario(usuario);

                var usuarioResponse = usuario.Adapt<UsuarioModel>();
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
        public async Task<ActionResult> AsignarRol([FromBody] int usuarioId, int rolId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await usuarioInteractor.AsignarRol(usuarioId, rolId);
                return Ok("Rol asignado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al asignar rol: {ex.Message}");
            }
        }

        [HttpPost("remover-rol")]
        public async Task<ActionResult> RemoverRol([FromBody] int usuarioId, int rolId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await usuarioInteractor.RemoverRol(usuarioId, rolId);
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
        public async Task<ActionResult> AsignarTenant([FromBody] int usuarioId, int tenantId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await usuarioInteractor.AsignarTenant(usuarioId, tenantId);
                return Ok("Tenant asignado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al asignar tenant: {ex.Message}");
            }
        }

        [HttpPost("remover-tenant")]
        public async Task<ActionResult> RemoverTenant([FromBody] int usuarioId, int tenantId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await usuarioInteractor.RemoverTenant(usuarioId, tenantId);
                return Ok("Tenant removido exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al remover tenant: {ex.Message}");
            }
        }
    }
}