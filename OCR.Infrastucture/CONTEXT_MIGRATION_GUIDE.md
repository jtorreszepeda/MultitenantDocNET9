# Guía de Migración del Contexto OCR

## Cambios Implementados en el Contexto

Se ha actualizado completamente el `OCRContext` con las siguientes mejoras:

### 1. Configuración Completa de Entidades

- **Tenant**: Configuración con índices únicos, restricciones de longitud y valores por defecto
- **Usuario**: Configuración completa con hash de contraseña, índice único en email
- **Rol**: Configuración con índice único en clave
- **Permiso**: Configuración con índice único en clave  
- **Recurso**: Configuración con relación a Tenant y filtrado automático
- **UsuarioRol**: Configuración de clave compuesta y relaciones
- **RolPermiso**: Configuración de clave compuesta y relaciones
- **UsuarioTenant**: Configuración de clave compuesta y relaciones

### 2. Soporte para Multitenancy

- **Filtro Global**: Los recursos se filtran automáticamente por TenantId
- **TenantContextService**: Servicio scoped para manejar el contexto de tenant
- **Aplicación Automática**: TenantId se aplica automáticamente en SaveChanges

### 3. Índices para Rendimiento

- Índices únicos para claves y emails
- Índices compuestos para consultas frecuentes
- Índices de claves foráneas para mejor rendimiento

## Pasos para Aplicar los Cambios

### 1. Instalar EF Core Tools (si no está instalado)

```bash
dotnet tool install --global dotnet-ef
```

### 2. Generar la Migración

Desde la raíz del proyecto, ejecutar:

```bash
dotnet ef migrations add UpdateContextConfiguration --project OCR.Infrastucture --startup-project OCR.WebAPI
```

### 3. Revisar la Migración Generada

La migración debería incluir:
- Creación de índices únicos
- Configuración de restricciones de longitud
- Configuración de valores por defecto
- Configuración de relaciones de clave foránea

### 4. Aplicar la Migración

```bash
dotnet ef database update --project OCR.Infrastucture --startup-project OCR.WebAPI
```

### 5. Registrar Servicios en Program.cs

Asegúrate de registrar el servicio de contexto de tenant en `OCR.WebAPI/Program.cs`:

```csharp
using OCR.Infrastucture.Extensions;

// ... código existente ...

// Registrar servicios de infraestructura
builder.Services.AddInfrastructureServices();
```

### 6. Verificar el Middleware

El `TenantMiddleware` ya está actualizado para usar el nuevo `TenantContextService`.

## Características Implementadas

### Filtrado Automático por Tenant

```csharp
// Los recursos se filtran automáticamente por el tenant del usuario autenticado
var recursos = await context.Recursos.ToListAsync(); // Solo devuelve recursos del tenant actual
```

### Aplicación Automática de TenantId

```csharp
// Al agregar un nuevo recurso, el TenantId se aplica automáticamente
var recurso = new Recurso { Clave = "TEST", Descripcion = "Test" };
context.Recursos.Add(recurso);
await context.SaveChangesAsync(); // TenantId se aplica automáticamente
```

### Acceso al Contexto de Tenant

```csharp
// En cualquier servicio inyectado
public class MiServicio
{
    private readonly ITenantContextService _tenantContext;
    
    public MiServicio(ITenantContextService tenantContext)
    {
        _tenantContext = tenantContext;
    }
    
    public void MiMetodo()
    {
        var tenantId = _tenantContext.CurrentTenantId; // ID del tenant actual
    }
}
```

## Notas Importantes

1. **Backup de Base de Datos**: Siempre haz backup antes de aplicar migraciones en producción
2. **Pruebas**: Prueba las migraciones en un entorno de desarrollo primero
3. **Datos Existentes**: Si hay datos existentes, pueden requerir scripts adicionales para cumplir con las nuevas restricciones
4. **Rendimiento**: Los nuevos índices mejorarán el rendimiento de las consultas frecuentes

## Resolución de Problemas

### Error: Duplicate key name
Si recibes errores de nombres de índice duplicados, puede que necesites eliminar índices existentes manualmente antes de aplicar la migración.

### Error: Cannot insert NULL
Si hay datos existentes que no cumplen con las nuevas restricciones NOT NULL, será necesario actualizar esos datos primero.

### Error: Duplicate entry
Si hay datos duplicados que violan los nuevos índices únicos, será necesario limpiar los duplicados antes de aplicar la migración. 