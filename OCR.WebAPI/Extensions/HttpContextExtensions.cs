using System.Security.Claims;

namespace OCR.WebAPI.Extensions
{
    public static class HttpContextExtensions
    {
        /// <summary>
        /// Obtiene el TenantId del contexto HTTP actual
        /// </summary>
        /// <param name="context">El contexto HTTP</param>
        /// <returns>El TenantId si está disponible, null en caso contrario</returns>
        public static int? GetTenantId(this HttpContext context)
        {
            if (context.Items.TryGetValue("TenantId", out var tenantIdObj) && tenantIdObj is int tenantId)
            {
                return tenantId;
            }
            
            return null;
        }

        /// <summary>
        /// Obtiene el TenantId del claim del usuario autenticado
        /// </summary>
        /// <param name="context">El contexto HTTP</param>
        /// <returns>El TenantId si está disponible, null en caso contrario</returns>
        public static int? GetTenantIdFromClaims(this HttpContext context)
        {
            var tenantIdClaim = context.User?.FindFirst("tenant_id");
            
            if (tenantIdClaim != null && int.TryParse(tenantIdClaim.Value, out int tenantId))
            {
                return tenantId;
            }
            
            return null;
        }

        /// <summary>
        /// Obtiene el ID del usuario autenticado
        /// </summary>
        /// <param name="context">El contexto HTTP</param>
        /// <returns>El ID del usuario si está disponible, null en caso contrario</returns>
        public static int? GetUserId(this HttpContext context)
        {
            var userIdClaim = context.User?.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            
            return null;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un rol específico
        /// </summary>
        /// <param name="context">El contexto HTTP</param>
        /// <param name="role">El rol a verificar</param>
        /// <returns>True si el usuario tiene el rol, false en caso contrario</returns>
        public static bool HasRole(this HttpContext context, string role)
        {
            return context.User?.IsInRole(role) ?? false;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un permiso específico
        /// </summary>
        /// <param name="context">El contexto HTTP</param>
        /// <param name="permission">El permiso a verificar</param>
        /// <returns>True si el usuario tiene el permiso, false en caso contrario</returns>
        public static bool HasPermission(this HttpContext context, string permission)
        {
            var permissionClaims = context.User?.FindAll("permission")?.Select(c => c.Value);
            return permissionClaims?.Contains(permission) ?? false;
        }
    }
} 