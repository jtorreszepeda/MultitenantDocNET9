# Script de Datos Iniciales (SeedData)

## Descripción

El script de datos iniciales (`SeedData.cs`) es responsable de crear los elementos básicos necesarios para el funcionamiento del sistema OCR cuando se ejecuta por primera vez. Este script asegura que el sistema tenga una configuración mínima viable para comenzar a operar.

## Contenido de los Datos Iniciales

### 1. Permisos Básicos

El sistema crea automáticamente **22 permisos** organizados en las siguientes categorías:

#### Permisos de Usuario
- `USUARIOS_LEER` - Ver la lista de usuarios
- `USUARIOS_CREAR` - Crear nuevos usuarios
- `USUARIOS_EDITAR` - Modificar usuarios existentes
- `USUARIOS_ELIMINAR` - Eliminar usuarios
- `USUARIOS_ASIGNAR_ROLES` - Asignar roles a usuarios

#### Permisos de Roles
- `ROLES_LEER` - Ver la lista de roles
- `ROLES_CREAR` - Crear nuevos roles
- `ROLES_EDITAR` - Modificar roles existentes
- `ROLES_ELIMINAR` - Eliminar roles

#### Permisos de Tenants
- `TENANTS_LEER` - Ver la lista de tenants
- `TENANTS_CREAR` - Crear nuevos tenants
- `TENANTS_EDITAR` - Modificar tenants existentes
- `TENANTS_ELIMINAR` - Eliminar tenants

#### Permisos de Recursos/OCR
- `RECURSOS_LEER` - Ver recursos de OCR
- `RECURSOS_CREAR` - Crear nuevos recursos de OCR
- `RECURSOS_EDITAR` - Modificar recursos de OCR
- `RECURSOS_ELIMINAR` - Eliminar recursos de OCR

#### Permisos Administrativos
- `ADMIN_SISTEMA` - Acceso total al sistema
- `CONFIGURACION_SISTEMA` - Modificar configuraciones del sistema

#### Permisos de Reportes
- `REPORTES_VER` - Ver reportes del sistema
- `REPORTES_EXPORTAR` - Exportar reportes

### 2. Roles Predeterminados

El sistema crea **5 roles** con diferentes niveles de acceso:

#### SUPERADMIN
- **Descripción**: Administrador del sistema con acceso total
- **Permisos**: Todos los permisos disponibles
- **Uso**: Administración general del sistema y todos los tenants

#### ADMIN_TENANT
- **Descripción**: Administrador de un tenant específico
- **Permisos**: Gestión de usuarios, roles básicos, recursos y reportes dentro de su tenant
- **Uso**: Administración de un tenant particular

#### USUARIO_OPERADOR
- **Descripción**: Usuario operativo que puede usar funcionalidades de OCR
- **Permisos**: Crear, editar y leer recursos, ver reportes
- **Uso**: Operación normal del sistema OCR

#### USUARIO_CONSULTA
- **Descripción**: Usuario con acceso de solo lectura
- **Permisos**: Solo lectura de recursos y reportes
- **Uso**: Consulta de información sin capacidad de modificación

#### INVITADO
- **Descripción**: Acceso limitado para usuarios invitados
- **Permisos**: Solo lectura de recursos
- **Uso**: Acceso muy básico para usuarios temporales

### 3. Tenant por Defecto

Se crea un tenant principal del sistema:

- **Clave**: `SISTEMA`
- **Nombre**: `Sistema OCR`
- **Descripción**: Tenant principal del sistema OCR para administración general
- **Estado**: Activo
- **Contacto**: admin@ocr.sistema

### 4. Usuario Administrador

Se crea un usuario administrador del sistema:

- **Email**: `admin@ocr.sistema`
- **Contraseña temporal**: `admin`
- **Nombre**: Administrador Sistema
- **Rol asignado**: SUPERADMIN
- **Tenant asignado**: SISTEMA

> ⚠️ **IMPORTANTE**: La contraseña temporal debe cambiarse en el primer inicio de sesión.

## Uso del Script

### Método Principal

```csharp
await SeedData.InicializarDatosAsync(context, passwordHasher, logger);
```

### Usando las Extensiones

```csharp
// En Program.cs o Startup.cs
await app.Services.InicializarBaseDatos();
```

### Verificación de Datos Existentes

```csharp
bool datosExisten = await SeedData.DatosIniciales_YaExisten(context);
```

### Limpieza de Datos (Solo para desarrollo)

```csharp
await SeedData.LimpiarDatosIniciales(context, logger);
```

## Consideraciones de Seguridad

1. **Contraseña Temporal**: El usuario administrador se crea con una contraseña temporal que DEBE cambiarse inmediatamente.

2. **Verificación de Existencia**: El script verifica si ya existen datos antes de crear duplicados.

3. **Hash de Contraseñas**: Las contraseñas se almacenan usando hash seguro con salt.

4. **Logging**: Todas las operaciones se registran para auditoría.

## Flujo de Ejecución

1. **Verificación**: Se verifica si ya existen permisos o roles
2. **Permisos**: Se crean los permisos básicos del sistema
3. **Roles**: Se crean los roles predeterminados
4. **Asignaciones**: Se asignan permisos a cada rol
5. **Tenant**: Se crea el tenant del sistema
6. **Usuario Admin**: Se crea el usuario administrador
7. **Relaciones**: Se asignan roles y tenant al administrador
8. **Persistencia**: Se guardan todos los cambios

## Integración con la Aplicación

Para integrar este script en tu aplicación, agregue la siguiente línea en el `Program.cs` de la WebAPI:

```csharp
// Después de configurar la aplicación
await app.Services.InicializarBaseDatos();
```

Esto asegurará que los datos iniciales se creen automáticamente al iniciar la aplicación si no existen.

## Mantenimiento

- **Agregar nuevos permisos**: Modificar el método `CrearPermisosBasicos`
- **Crear nuevos roles**: Modificar el método `CrearRolesPredeterminados`
- **Cambiar asignaciones**: Modificar el método `AsignarPermisosARoles`
- **Modificar usuario admin**: Modificar el método `CrearAdministradorSistema`

## Logs Generados

El script genera logs informativos durante su ejecución:

- Inicio y fin del proceso
- Cantidad de elementos creados
- Verificaciones de existencia
- Errores y advertencias
- Advertencia sobre contraseña temporal

Estos logs son útiles para el monitoreo y debugging del proceso de inicialización. 