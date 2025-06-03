using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using OCR.Domain.Entities;

namespace OCR.Infrastucture.Services
{
    public interface IJwtGenerator
    {
        Task<string> GenerateToken(Usuario usuario, int tenantId, List<Rol> roles, List<Permiso> permisos);
        (bool isValid, ClaimsPrincipal claimsPrincipal) ValidateToken(string token);
    }

    public class JwtGenerator : IJwtGenerator
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtGenerator> _logger;

        public JwtGenerator(IConfiguration configuration, ILogger<JwtGenerator> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> GenerateToken(Usuario usuario, int tenantId, List<Rol> roles, List<Permiso> permisos)
        {
            try
            {
                // Obtener configuración del JWT
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var secretKey = jwtSettings["SecretKey"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];
                var expirationInMinutes = int.Parse(jwtSettings["ExpirationInMinutes"] ?? "60");

                // Preparar clave de seguridad
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Crear lista de claims
                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim("tenant_id", tenantId.ToString())
                };

                // Agregar roles como claims
                foreach (var rol in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, rol.Clave));
                }

                // Agregar permisos como claims
                foreach (var permiso in permisos)
                {
                    claims.Add(new Claim("permission", permiso.Clave));
                }

                // Configurar token
                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(expirationInMinutes),
                    signingCredentials: creds
                );

                // Generar el token como string
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar token JWT");
                throw new ApplicationException("Error al generar token JWT", ex);
            }
        }

        public (bool isValid, ClaimsPrincipal claimsPrincipal) ValidateToken(string token)
        {
            try
            {
                // Obtener la clave secreta desde configuración
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var secretKey = jwtSettings["SecretKey"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];

                // Configurar los parámetros de validación
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    ClockSkew = TimeSpan.Zero // Sin tolerancia para el vencimiento del token
                };

                // Realizar la validación
                var handler = new JwtSecurityTokenHandler();
                var claimsPrincipal = handler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                // Devolver el resultado de validación
                return (true, claimsPrincipal);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al validar token JWT");
                return (false, null);
            }
        }
    }
}