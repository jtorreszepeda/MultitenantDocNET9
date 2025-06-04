using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCR.Application.Interfaces;
using OCR.Infrastucture.Services;
using OCR.Shared.DTOs;

namespace OCR.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthInteractor _authInteractor;
        private readonly IJwtGenerator _jwtGenerator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthInteractor authInteractor,
            IJwtGenerator jwtGenerator,
            ILogger<AuthController> logger)
        {
            _authInteractor = authInteractor;
            _jwtGenerator = jwtGenerator;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var usuario = await _authInteractor.Login(request.Email, request.Password);

                if (usuario == null)
                {
                    _logger.LogWarning("Intento de login fallido para email: {Email}", request.Email);
                    return Unauthorized("Credenciales inválidas");
                }

                var roles = await _authInteractor.ObtenerRolesUsuario(usuario.Id);
                
                var permisos = await _authInteractor.ObtenerPermisosUsuario(usuario.Id);
                var tenants = await _authInteractor.ObtenerTenantsUsuario(usuario.Id);

                // Para el primer tenant (puede mejorarse para soportar selección de tenant)
                var tenantActual = tenants.FirstOrDefault();
                if (tenantActual == null)
                {
                    return BadRequest("El usuario no tiene tenants asignados");
                }

                // Generar token JWT
                var token = await _jwtGenerator.GenerateToken(usuario, tenantActual.Id, roles, permisos);

                var response = new LoginResponse
                {
                    Token = token,
                    Usuario = new UsuarioModel
                    {
                        Id = usuario.Id,
                        Email = usuario.Email,
                        Nombre = usuario.Nombre,
                        Apellido = usuario.Apellido ?? string.Empty
                    },
                    Tenant = new TenantModel
                    {
                        Id = tenantActual.Id,
                        Nombre = tenantActual.Nombre
                    },
                    Roles = roles.ToDictionary(r => r.Id, r => r.Nombre),
                    Permisos = permisos.Select(p => p.Clave).ToList(),
                    ExpiresAt = DateTime.UtcNow.AddMinutes(480), // 8 horas
                    Success = true,
                    Message = "Login exitoso"
                };

                _logger.LogInformation("Login exitoso para usuario: {Email}, Tenant: {TenantId}",
                    request.Email, tenantActual.Id);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en el login para email: {Email}", request.Email);
                return BadRequest($"Error en el login: {ex.Message}");
            }
        }

        [HttpPost("validar-token")]
        [Authorize]
        public async Task<ActionResult<bool>> ValidarToken()
        {
            try
            {
                // El token ya fue validado por el middleware de JWT
                // Aquí podemos agregar validaciones adicionales si es necesario
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var tenantIdClaim = User.FindFirst("tenant_id");

                if (userIdClaim != null && tenantIdClaim != null &&
                    int.TryParse(userIdClaim.Value, out int userId) &&
                    int.TryParse(tenantIdClaim.Value, out int tenantId))
                {
                    var esValido = await _authInteractor.ValidarToken(userId, tenantId);
                    return Ok(esValido);
                }

                return Ok(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token");
                return BadRequest($"Error al validar token: {ex.Message}");
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UsuarioModel>> ObtenerUsuarioActual()
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized();
                }

                var roles = await _authInteractor.ObtenerRolesUsuario(userId);
                var permisos = await _authInteractor.ObtenerPermisosUsuario(userId);
                var tenants = await _authInteractor.ObtenerTenantsUsuario(userId);

                var response = new UsuarioModel
                {
                    Id = userId,
                    Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty,
                    Nombre = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? string.Empty,
                    Apellido = User.FindFirst("apellido")?.Value ?? string.Empty
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener información del usuario actual");
                return BadRequest($"Error al obtener información del usuario: {ex.Message}");
            }
        }

        [HttpGet("roles/{usuarioId}")]
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<List<RolModel>>> ObtenerRolesUsuario(int usuarioId)
        {
            try
            {
                var roles = await _authInteractor.ObtenerRolesUsuario(usuarioId);
                var rolesDto = roles.Adapt<List<RolModel>>();
                return Ok(rolesDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener roles del usuario {UsuarioId}", usuarioId);
                return BadRequest($"Error al obtener roles: {ex.Message}");
            }
        }

        [HttpGet("permisos/{usuarioId}")]
        [Authorize(Policy = "AdminTenant")]
        public async Task<ActionResult<List<PermisoModel>>> ObtenerPermisosUsuario(int usuarioId)
        {
            try
            {
                var permisos = await _authInteractor.ObtenerPermisosUsuario(usuarioId);
                var permisosDto = permisos.Adapt<List<PermisoModel>>();
                return Ok(permisosDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener permisos del usuario {UsuarioId}", usuarioId);
                return BadRequest($"Error al obtener permisos: {ex.Message}");
            }
        }

        [HttpPost("verificar-permiso")]
        [Authorize]
        public async Task<ActionResult<bool>> VerificarPermisoUsuario([FromBody] int usuarioId, string clavePermiso)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var tienePermiso = await _authInteractor.VerificarPermisoUsuario(usuarioId, clavePermiso);
                return Ok(tienePermiso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar permiso para usuario {UsuarioId}", usuarioId);
                return BadRequest($"Error al verificar permiso: {ex.Message}");
            }
        }

        [HttpPost("debug-admin")]
        public async Task<ActionResult> DebugAdmin()
        {
            try
            {
                // TODO: Solo para desarrollo - REMOVER EN PRODUCCIÓN
                var usuario = await _authInteractor.Login("admin@ocr.sistema", "admin");
                
                if (usuario != null)
                {
                    return Ok(new { 
                        Message = "Usuario encontrado y contraseña válida",
                        UsuarioId = usuario.Id,
                        Email = usuario.Email,
                        Activo = usuario.Activo
                    });
                }
                else
                {
                    return Ok(new { 
                        Message = "Usuario no encontrado o contraseña inválida"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear admin principal");
                return BadRequest($"Error al crear admin principal: {ex.Message}");
            }
        }
    }
}