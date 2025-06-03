using System.Security.Claims;
using OCR.Infrastucture.Services;

namespace OCR.WebAPI.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantMiddleware> _logger;

        public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContextService tenantContextService)
        {
            try
            {
                // Extraer TenantId del token JWT si el usuario está autenticado
                if (context.User.Identity.IsAuthenticated)
                {
                    var tenantIdClaim = context.User.FindFirst("tenant_id");
                    
                    if (tenantIdClaim != null && int.TryParse(tenantIdClaim.Value, out int tenantId))
                    {
                        // Establecer el TenantId en el servicio de contexto
                        tenantContextService.SetCurrentTenant(tenantId);
                        
                        // También mantener en HttpContext.Items para compatibilidad
                        context.Items["TenantId"] = tenantId;
                        
                        _logger.LogDebug("TenantId {TenantId} establecido en el contexto para el usuario {UserId}", 
                            tenantId, context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    }
                    else
                    {
                        _logger.LogWarning("Token JWT válido pero sin claim tenant_id para el usuario {UserId}", 
                            context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    }
                }
                else
                {
                    // Limpiar el contexto si no hay usuario autenticado
                    tenantContextService.ClearCurrentTenant();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar el middleware de tenant");
                // Continuar con la ejecución aunque haya un error en el middleware
            }

            await _next(context);
        }
    }

    // Extensión para facilitar el registro del middleware
    public static class TenantMiddlewareExtensions
    {
        public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TenantMiddleware>();
        }
    }
} 