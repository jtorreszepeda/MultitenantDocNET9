using Mapster;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantController : ControllerBase
    {
        readonly ITenantInteractor itenantInteractor;

        public TenantController(ITenantInteractor tenantInteractor)
        {
            itenantInteractor = tenantInteractor;
        }

        [HttpPost]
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
        public ActionResult<IEnumerable<TenantModel>> GetTenants()
        {
            try
            {
                var tenants = itenantInteractor.GetTenants();
                var tenantsDto = tenants.Adapt<List<TenantModel>>();
                return Ok(tenantsDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenants: {ex.Message}");
            }
        }

        [HttpGet("active")]
        public ActionResult<IEnumerable<TenantModel>> GetActiveTenants()
        {
            try
            {
                var tenants = itenantInteractor.GetActiveTenants();
                var tenantsDto = tenants.Adapt<List<TenantModel>>();
                return Ok(tenantsDto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener tenants activos: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<TenantModel> GetTenantById(int id)
        {
            try
            {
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
        public ActionResult<IEnumerable<UsuarioModel>> GetUsuariosByTenant(int tenantId)
        {
            try
            {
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
