# PRD: Implementación de Autenticación, Autorización y Multitenancy en Proyecto OCR

## 1. Introducción

El proyecto OCR actualmente sigue una arquitectura hexagonal con una clara separación entre dominio, aplicación, infraestructura e interfaces de usuario. Se propone implementar un sistema de autenticación, autorización y soporte para multitenancy manteniendo esta arquitectura y añadiendo las características necesarias de forma simple pero efectiva.

## 2. Objetivos

- Implementar un sistema de autenticación y autorización
- Soportar multitenancy para que cada inquilino tenga acceso solo a sus propios recursos
- Mantener la arquitectura hexagonal existente
- Implementar una solución segura siguiendo las mejores prácticas

## 3. Requisitos Funcionales

### 3.1 Registro y Gestión de Tenants

- Registro de nuevos tenants (organizaciones/empresas)
- Panel de administración para gestionar tenants
- Cada tenant tendrá un identificador único y datos básicos (nombre, descripción, etc.)
- Opción para activar/desactivar tenants completos

### 3.2 Registro y Gestión de Usuarios

- Registro de usuarios dentro de un tenant específico
- El primer usuario de un tenant será automáticamente administrador del tenant
- Un administrador de sistema podrá crear nuevos usuarios en cualquier tenant
- Los administradores de tenant podrán crear usuarios en su propio tenant
- Los usuarios deberán tener un email único dentro del sistema completo
- Cada usuario estará vinculado a un tenant específico (o varios en futuras versiones)

### 3.3 Autenticación

- Inicio de sesión con email y contraseña
- Validación de pertenencia al tenant durante el login
- Cierre de sesión
- Recuperación de contraseña (fase futura)

### 3.4 Autorización

- Roles de usuario: Administrador de Sistema, Administrador de Tenant, Usuario estándar
- Permisos basados en roles para el acceso a recursos
- Control de acceso a nivel de API

### 3.5 Multitenancy

- Cada usuario pertenecerá a un inquilino (tenant)
- Los usuarios solo pueden ver y manipular recursos de su propio inquilino
- Administradores de inquilino pueden gestionar usuarios de su propio inquilino

## 4. Flujo de Trabajo de Registro y Autenticación

### 4.1 Registro de un nuevo Tenant

1. Un usuario administrador de sistema inicia el registro de un nuevo tenant
2. Se ingresan los datos del tenant (nombre, descripción, información de contacto)
3. El sistema genera un identificador único para el tenant
4. Se crea automáticamente un usuario administrador para ese tenant
5. Se envía un email de invitación al administrador del tenant con instrucciones para completar su registro

### 4.2 Registro de usuarios

1. **Primer administrador de tenant**:
   - Recibe email de invitación
   - Accede al enlace proporcionado
   - Completa su información personal
   - Establece una contraseña
   - Es asignado automáticamente como Administrador de Tenant

2. **Usuarios regulares** (por administrador de tenant):
   - El administrador de tenant crea el usuario desde el panel
   - El sistema envía email de invitación al nuevo usuario
   - El usuario completa su información y establece contraseña
   - El usuario queda vinculado al tenant del administrador que lo creó

3. **Auto-registro** (opcional, para fase futura):
   - Un usuario solicita acceso a un tenant específico
   - El administrador del tenant recibe la solicitud y la aprueba/rechaza
   - Si es aprobada, el usuario recibe confirmación y acceso al tenant

### 4.3 Autenticación

1. El usuario accede a la página de inicio de sesión
2. Ingresa su email y contraseña
3. El sistema verifica las credenciales
4. Si son correctas, el sistema identifica el tenant al que pertenece
5. Se genera un token JWT con información de usuario, tenant y roles
6. El usuario es redirigido a la página principal con acceso a los recursos de su tenant

## 5. Arquitectura Propuesta

### 5.1 Dominio

Nuevas entidades a crear:
- `Usuario`: Representa un usuario del sistema
- `Rol`: Define roles de usuario (Admin Sistema, Admin Tenant, Usuario)
- `Permiso`: Define permisos específicos
- `UsuarioTenant`: Relación entre usuarios y tenants

Consideraciones:
- La entidad `Tenant` ya existe y servirá como base para la implementación multitenancy
- Todas las entidades existentes deben asociarse con un Tenant

### 5.2 Modificaciones al Contexto de Datos

1. Implementar un filtro global basado en el tenant actual para filtrar datos automáticamente
2. Añadir middleware para determinar el tenant del usuario actual
3. Modificar el contexto para incluir el TenantId en todas las consultas

### 5.3 Autenticación y Autorización

1. Utilizar JWT (JSON Web Tokens) para la autenticación
2. Implementar políticas de autorización basadas en roles y permisos
3. Utilizar Claims para almacenar información del tenant del usuario

### 5.4 Frontend (Blazor WebAssembly)

1. Implementar páginas de login, registro de tenant y registro de usuario
2. Almacenar el token JWT en el almacenamiento local
3. Enviar el token en cada solicitud HTTP
4. Implementar interceptor para manejar respuestas 401/403

## 6. Cambios Específicos por Proyecto

### 6.1 OCR.Domain

1. Nuevas entidades:
   - `Usuario`: Id, Email, Password (hash), Nombre, Apellido, Activo, FechaCreacion
   - `Rol`: Id, Nombre, Descripcion
   - `Permiso`: Id, Nombre, Descripcion
   - `UsuarioRol`: UsuarioId, RolId
   - `RolPermiso`: RolId, PermisoId
   - `UsuarioTenant`: UsuarioId, TenantId, FechaAsignacion

2. Nuevas interfaces:
   - `IUsuarioRepository`
   - `IRolRepository`
   - `IPermisoRepository`
   - `IAuthRepository`

3. Modificación de entidades existentes:
   - Añadir `TenantId` a todas las entidades que lo requieran
   - Actualizar `Tenant` para incluir más información si es necesario

### 6.2 OCR.Application

1. Nuevos servicios:
   - `AuthInteractor`: Gestión de autenticación y tokens
   - `UsuarioInteractor`: Gestión de usuarios
   - `RolInteractor`: Gestión de roles
   - `TenantInteractor`: Gestión de tenants (ampliar el existente)

2. Nuevas interfaces:
   - `IAuthInteractor`
   - `IUsuarioInteractor`
   - `IRolInteractor`

3. DTOs de autenticación:
   - `LoginRequestDTO`: Email, Password
   - `LoginResponseDTO`: Token, Usuario, Tenant, Roles
   - `RegistroTenantDTO`: Datos del tenant y del administrador inicial
   - `RegistroUsuarioDTO`: Datos del usuario y referencia al tenant

### 6.3 OCR.Infrastructure

1. Configuración de JWT en servicios
2. Implementación de repositorios:
   - `UsuarioRepository`
   - `RolRepository`
   - `AuthRepository`

3. Modificación de `OCRContext`:
   - Implementar filtro global para tenant
   - Configurar relaciones entre entidades

4. Servicios de infraestructura:
   - `PasswordHasher`: Para hash y verificación de contraseñas
   - `JwtGenerator`: Para generación de tokens
   - `EmailService`: Para envío de invitaciones y notificaciones

### 6.4 OCR.WebAPI

1. Nuevos controladores:
   - `AuthController`: Login, registro de usuarios
   - `TenantController`: Registro y gestión de tenants (ampliar el existente)
   - `UsuariosController`: Gestión de usuarios
   - `RolesController`: Gestión de roles

2. Middleware:
   - `TenantMiddleware`: Para extraer y validar el tenant en cada solicitud

3. Configuración:
   - JWT en `Program.cs`
   - Políticas de autorización

### 6.5 OCR.ClientWASM

1. Nuevos servicios:
   - `AuthService`: Gestión de autenticación
   - `UsuarioService`: Gestión de usuarios
   - `TenantService`: Gestión de tenants

2. Nuevas páginas:
   - `Login.razor`
   - `RegistroTenant.razor`
   - `RegistroUsuario.razor`
   - `GestionUsuarios.razor`
   - `GestionTenants.razor`

3. Componentes:
   - `AuthenticationStateProvider` personalizado para JWT
   - Interceptor HTTP para token

## 7. Seguridad

1. Almacenar contraseñas con hash y salt (usando BCrypt)
2. Tokens JWT firmados con clave secreta
3. HTTPS para todas las comunicaciones
4. Validación de entradas en frontend y backend
5. Protección contra CSRF

## 8. Plan de Implementación

### Fase 1: Preparación
- Crear entidades e interfaces de dominio
- Configurar EF Core para filtros de tenant
- Implementar servicios básicos de autenticación

### Fase 2: Backend
- Implementar JWT y middleware de autenticación
- Implementar políticas de autorización
- Crear endpoints de API para autenticación
- Implementar registro de tenants y usuarios

### Fase 3: Frontend
- Crear páginas de login, registro de tenant y registro de usuario
- Implementar almacenamiento y gestión de tokens
- Añadir interceptor HTTP para tokens

### Fase 4: Pruebas y Refinamiento
- Probar flujos de autenticación y registro
- Verificar filtrado correcto por tenant
- Refinar políticas de seguridad

## 9. Consideraciones Futuras

- Autenticación con proveedores externos (Google, Microsoft)
- Autenticación de dos factores
- Gestión avanzada de permisos
- Auditoría de acciones de usuario
- Soporte para usuarios pertenecientes a múltiples tenants

## 10. Conclusión

Esta implementación proporcionará un sistema de autenticación, autorización y multitenancy simple pero efectivo, manteniendo la arquitectura hexagonal existente y siguiendo las mejores prácticas de seguridad. El enfoque en el proceso de registro de tenants y usuarios garantizará un correcto flujo de trabajo desde el inicio de la aplicación. 