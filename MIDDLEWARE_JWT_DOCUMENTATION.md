# Documentación: Middleware de Autenticación y Tenant

## Resumen

Este documento describe la implementación del middleware de autenticación JWT y el middleware de tenant para el proyecto OCR. La implementación sigue las mejores prácticas de .NET 9 y proporciona un sistema robusto de autenticación y multitenancy.

## Componentes Implementados

### 1. TenantMiddleware

**Ubicación**: `OCR.WebAPI/Middleware/TenantMiddleware.cs`

#### Funcionalidad
- Extrae el `TenantId` del token JWT del usuario autenticado
- Almacena el `TenantId` en `HttpContext.Items` para acceso en toda la aplicación
- Proporciona logging detallado para debugging

#### Flujo de Ejecución
1. Verifica si el usuario está autenticado
2. Busca el claim `tenant_id` en el token JWT
3. Convierte y almacena el TenantId en el contexto HTTP
4. Registra logs para monitoreo y debugging

#### Código de Ejemplo
```csharp
// Uso en el pipeline de middleware
app.UseTenantMiddleware();

// Acceso al TenantId en controladores
var tenantId = HttpContext.GetTenantId();
```

### 2. Configuración JWT

**Ubicación**: `OCR.WebAPI/Program.cs`

#### Características
- Autenticación basada en Bearer tokens
- Validación completa de tokens (issuer, audience, lifetime, signing key)
- Políticas de autorización basadas en roles
- Eventos de logging para autenticación fallida y exitosa

#### Configuración de Políticas
```csharp
services.AddAuthorization(options =>
{
    options.AddPolicy("AdminSistema", policy =>
        policy.RequireRole("ADMIN_SISTEMA"));
    
    options.AddPolicy("AdminTenant", policy =>
        policy.RequireRole("ADMIN_TENANT", "ADMIN_SISTEMA"));
    
    options.AddPolicy("Usuario", policy =>
        policy.RequireRole("USUARIO", "ADMIN_TENANT", "ADMIN_SISTEMA"));
    
    options.AddPolicy("RequiresTenant", policy =>
        policy.RequireClaim("tenant_id"));
});
```

### 3. AuthController Actualizado

**Ubicación**: `OCR.WebAPI/Controllers/AuthController.cs`

#### Endpoints Implementados

##### POST /auth/login
- **Descripción**: Autenticación de usuario con generación de token JWT
- **Request**: `{ "email": "string", "password": "string" }`
- **Response**: Token JWT completo con información de usuario, tenant, roles y permisos
- **Ejemplo de Response**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "usuario": {
    "id": 1,
    "email": "admin@ocr.sistema",
    "nombre": "Administrador",
    "apellido": "Sistema"
  },
  "tenant": {
    "id": 1,
    "nombre": "Sistema OCR"
  },
  "roles": ["ADMIN_SISTEMA"],
  "permisos": ["GESTIONAR_USUARIOS", "GESTIONAR_TENANTS", ...],
  "expiresAt": "2024-01-15T18:00:00Z"
}
```

##### GET /auth/me
- **Descripción**: Obtiene información del usuario autenticado
- **Autorización**: Requiere token JWT válido
- **Response**: Información completa del usuario con roles, permisos y tenants

##### POST /auth/validar-token
- **Descripción**: Valida un token JWT
- **Autorización**: Requiere token JWT válido
- **Response**: Boolean indicando validez

### 4. Extensiones de HttpContext

**Ubicación**: `OCR.WebAPI/Extensions/HttpContextExtensions.cs`

#### Métodos Disponibles
- `GetTenantId()`: Obtiene el TenantId del contexto
- `GetTenantIdFromClaims()`: Obtiene el TenantId de los claims JWT
- `GetUserId()`: Obtiene el ID del usuario autenticado
- `HasRole(string role)`: Verifica si el usuario tiene un rol específico
- `HasPermission(string permission)`: Verifica si el usuario tiene un permiso específico

## Configuración

### appsettings.json
```json
{
  "JwtSettings": {
    "SecretKey": "EstoEsUnaClaveSuperSecretaParaJWTQueDebeSerDe32CaracteresOMas!@#$%",
    "Issuer": "OCR.WebAPI",
    "Audience": "OCR.ClientWASM",
    "ExpirationInMinutes": "480"
  }
}
```

### appsettings.Development.json
```json
{
  "Logging": {
    "LogLevel": {
      "OCR.WebAPI.Middleware.TenantMiddleware": "Debug",
      "OCR.WebAPI.Controllers.AuthController": "Debug"
    }
  },
  "JwtSettings": {
    "ExpirationInMinutes": "1440"
  }
}
```

## Flujo de Autenticación

1. **Login del Usuario**
   - Usuario envía credenciales a `/auth/login`
   - Sistema valida credenciales
   - Sistema obtiene roles, permisos y tenants del usuario
   - Sistema genera token JWT con claims apropiados
   - Sistema retorna token y información del usuario

2. **Solicitudes Autenticadas**
   - Cliente incluye token JWT en header `Authorization: Bearer {token}`
   - Middleware JWT valida el token
   - TenantMiddleware extrae TenantId del token
   - Controlador procesa solicitud con contexto de usuario y tenant

3. **Autorización**
   - Sistema verifica roles requeridos por endpoint
   - Sistema verifica permisos granulares si es necesario
   - Sistema permite o deniega acceso basado en políticas

## Seguridad

### Características Implementadas
- ✅ Tokens JWT firmados con clave secreta
- ✅ Validación completa de tokens (issuer, audience, lifetime)
- ✅ Claims personalizados para tenant y permisos
- ✅ Políticas de autorización jerárquicas
- ✅ Logging de eventos de autenticación
- ✅ Manejo seguro de errores sin exposición de información sensible

### Consideraciones de Seguridad
- Las claves secretas deben ser de al menos 32 caracteres
- Los tokens tienen expiración configurable
- Los logs no deben contener información sensible
- HTTPS es recomendado para producción

## Uso en Controladores

### Ejemplo Básico
```csharp
[Authorize]
[ApiController]
public class MiController : ControllerBase
{
    public IActionResult MiEndpoint()
    {
        var tenantId = HttpContext.GetTenantId();
        var userId = HttpContext.GetUserId();
        
        // Lógica específica del tenant
        return Ok();
    }
}
```

### Ejemplo con Políticas
```csharp
[Authorize(Policy = "AdminTenant")]
public class AdminController : ControllerBase
{
    [HttpPost]
    public IActionResult CrearUsuario()
    {
        if (!HttpContext.HasPermission("CREAR_USUARIOS"))
        {
            return Forbid();
        }
        
        // Lógica de creación
        return Ok();
    }
}
```

## Troubleshooting

### Problemas Comunes

1. **Token inválido o expirado**
   - Verificar configuración de `SecretKey`, `Issuer` y `Audience`
   - Verificar que el token no haya expirado
   - Revisar logs de autenticación fallida

2. **TenantId no disponible**
   - Verificar que el token contenga el claim `tenant_id`
   - Verificar que el TenantMiddleware esté registrado después de UseAuthentication()
   - Revisar logs del TenantMiddleware

3. **Problemas de autorización**
   - Verificar que el usuario tenga los roles requeridos
   - Verificar que las políticas estén configuradas correctamente
   - Usar `HttpContext.HasRole()` y `HttpContext.HasPermission()` para debugging

### Logs Útiles
```
// Autenticación exitosa
Token JWT validado exitosamente para el usuario: admin@ocr.sistema

// TenantId extraído
TenantId 1 extraído del token para el usuario 1

// Autenticación fallida
Falló la autenticación JWT: The token is expired
```

## Próximos Pasos

1. Implementar refresh tokens para renovación automática
2. Agregar middleware de rate limiting
3. Implementar auditoría de acciones
4. Agregar soporte para múltiples tenants por usuario
5. Implementar políticas de autorización más granulares basadas en recursos 