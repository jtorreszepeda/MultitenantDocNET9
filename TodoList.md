# TodoList: Implementación de Autenticación, Autorización y Multitenancy

## Priorización y Enfoque

Este TodoList está organizado para permitir una implementación incremental que mantenga la aplicación funcionando en todo momento, respetando la arquitectura hexagonal existente. Las tareas están agrupadas por fases y priorizadas según sus dependencias.

**Enfoque elegido**: Comenzar por el backend, implementando la estructura de dominio y la infraestructura básica, seguido por la API y finalmente el frontend. Esto permite tener una base sólida antes de desarrollar la interfaz de usuario.

## Fase 1: Preparación del Dominio e Infraestructura Básica

### 1.1 Entidades de Dominio (OCR.Domain)

- [x] **1.1.1** Actualizar entidad `Tenant` con campos adicionales (Estado, FechaCreacion, etc.)

  - Proyecto: `OCR.Domain/Entities/Tenant.cs`
  - Descripción: Añadir campos requeridos para el soporte multitenancy

- [x] **1.1.2** Crear entidad `Usuario`

  - Proyecto: `OCR.Domain/Entities/Usuario.cs`
  - Campos: Id, Email, PasswordHash, PasswordSalt, Nombre, Apellido, Activo, FechaCreacion
  - Considerar agregar propiedades de navegación

- [x] **1.1.3** Crear entidad `Rol`

  - Proyecto: `OCR.Domain/Entities/Rol.cs`
  - Campos: Id, Nombre, Descripcion, Clave

- [x] **1.1.4** Crear entidad `Permiso`

  - Proyecto: `OCR.Domain/Entities/Permiso.cs`
  - Campos: Id, Nombre, Descripcion, Clave

- [x] **1.1.5** Crear entidad `UsuarioRol`

  - Proyecto: `OCR.Domain/Entities/UsuarioRol.cs`
  - Campos: UsuarioId, RolId, FechaAsignacion

- [x] **1.1.6** Crear entidad `RolPermiso`

  - Proyecto: `OCR.Domain/Entities/RolPermiso.cs`
  - Campos: RolId, PermisoId

- [x] **1.1.7** Crear entidad `UsuarioTenant`
  - Proyecto: `OCR.Domain/Entities/UsuarioTenant.cs`
  - Campos: UsuarioId, TenantId, FechaAsignacion, Activo

### 1.2 Interfaces de Repositorio (OCR.Domain)

- [x] **1.2.1** Crear interfaz `IUsuarioRepository`

  - Proyecto: `OCR.Domain/Interfaces/IUsuarioRepository.cs`
  - Métodos: Create, GetById, GetByEmail, Update, Delete, GetByTenant

- [x] **1.2.2** Crear interfaz `IRolRepository`

  - Proyecto: `OCR.Domain/Interfaces/IRolRepository.cs`
  - Métodos: Create, GetAll, GetById, Update, Delete

- [x] **1.2.3** Crear interfaz `IPermisoRepository`

  - Proyecto: `OCR.Domain/Interfaces/IPermisoRepository.cs`
  - Métodos: Create, GetAll, GetById, Update, Delete

- [x] **1.2.4** Crear interfaz `IAuthRepository`

  - Proyecto: `OCR.Domain/Interfaces/IAuthRepository.cs`
  - Métodos: Verificar credenciales, obtener roles y permisos

- [x] **1.2.5** Actualizar interfaz `ITenantRepository`
  - Proyecto: `OCR.Domain/Interfaces/ITenantRepository.cs`
  - Añadir: GetById, GetByNombre, GetActive, etc.

### 1.3 Modificaciones a Entidades Existentes (OCR.Domain)

- [x] **1.3.1** Añadir TenantId a la entidad `Recurso`
  - Proyecto: `OCR.Domain/Entities/Recurso.cs`
  - Descripción: Agregar propiedad TenantId para soportar multitenancy

## Fase 2: Infraestructura de Autenticación y Multitenancy

La tarea 2.1 se pasa para otra fase como 4.1

### 2.2 Implementación de Repositorios (OCR.Infrastucture)

- [x] **2.2.1** Crear `UsuarioRepository`

  - Proyecto: `OCR.Infrastucture/Repositories/UsuarioRepository.cs`
  - Descripción: Implementar IUsuarioRepository

- [x] **2.2.2** Crear `RolRepository`

  - Proyecto: `OCR.Infrastucture/Repositories/RolRepository.cs`
  - Descripción: Implementar IRolRepository

- [x] **2.2.3** Crear `PermisoRepository`

  - Proyecto: `OCR.Infrastucture/Repositories/PermisoRepository.cs`
  - Descripción: Implementar IPermisoRepository

- [x] **2.2.4** Crear `AuthRepository`

  - Proyecto: `OCR.Infrastucture/Repositories/AuthRepository.cs`
  - Descripción: Implementar IAuthRepository

- [x] **2.2.5** Actualizar `TenantRepository`
  - Proyecto: `OCR.Infrastucture/Repositories/TenantRepository.cs`
  - Descripción: Implementar nuevos métodos

### 2.3 Servicios de Infraestructura (OCR.Infrastucture)

- [x] **2.3.1** Crear `PasswordHasher`

  - Proyecto: `OCR.Infrastucture/Services/PasswordHasher.cs`
  - Descripción: Servicio para generar y verificar hashes de contraseñas

- [x] **2.3.2** Crear `JwtGenerator`

  - Proyecto: `OCR.Infrastucture/Services/JwtGenerator.cs`
  - Descripción: Servicio para generar y validar tokens JWT

- [x] **2.3.3** Crear `EmailService` (opcional para primera versión)
  - Proyecto: `OCR.Infrastucture/Services/EmailService.cs`
  - Descripción: Servicio para enviar correos electrónicos

### 2.4 Migración de Base de Datos

- [x] **2.4.1** Crear migración para nuevas entidades

  - Proyecto: `OCR.Infrastucture`
  - Descripción: Generar migración de EF Core para las nuevas tablas

- [x] **2.4.2** Crear script de datos iniciales
  - Proyecto: `OCR.Infrastucture/Migrations/SeedData.cs`
  - Descripción: Crear roles predeterminados, permisos y administrador inicial
  - **Archivos creados**:
    - `OCR.Infrastucture/Migrations/SeedData.cs` - Script principal de datos iniciales
    - `OCR.Infrastucture/Extensions/DatabaseExtensions.cs` - Métodos de extensión para facilitar el uso
    - `OCR.Infrastucture/README_SeedData.md` - Documentación detallada del script
  - **Datos incluidos**: 22 permisos, 5 roles, tenant por defecto, usuario admin (admin@ocr.sistema / admin)

## Fase 3: Capa de Aplicación

### 3.1 Interfaces de Aplicación (OCR.Application)

- [x] **3.1.1** Crear interfaz `IAuthInteractor`

  - Proyecto: `OCR.Application/Interfaces/IAuthInteractor.cs`
  - Métodos: Login, ValidarToken, Logout

- [x] **3.1.2** Crear interfaz `IUsuarioInteractor`

  - Proyecto: `OCR.Application/Interfaces/IUsuarioInteractor.cs`
  - Métodos: Crear, Obtener, Actualizar, Eliminar, AsignarRol, AsignarTenant

- [x] **3.1.3** Crear interfaz `IRolInteractor`

  - Proyecto: `OCR.Application/Interfaces/IRolInteractor.cs`
  - Métodos: Crear, Obtener, Actualizar, Eliminar, AsignarPermisos

- [x] **3.1.4** Crear interfaz `IPermisoInteractor`
  - Proyecto: `OCR.Application/Interfaces/IPermisoInteractor.cs`
  - Métodos: Crear, Obtener, Actualizar, Eliminar, ObtenerPorRol

### 3.2 DTOs (OCR.Application) No se van a implementar de momento

- **3.2.1** Crear DTOs de autenticación

  - Proyecto: `OCR.Application/DTOs/Auth/LoginRequestDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Auth/LoginResponseDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Auth/RegistroTenantDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Auth/RegistroUsuarioDTO.cs`

- **3.2.2** Crear DTOs de usuario

  - Proyecto: `OCR.Application/DTOs/Usuario/UsuarioDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Usuario/UsuarioCreacionDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Usuario/UsuarioActualizacionDTO.cs`

- **3.2.3** Crear DTOs de rol y permiso
  - Proyecto: `OCR.Application/DTOs/Rol/RolDTO.cs`
  - Proyecto: `OCR.Application/DTOs/Permiso/PermisoDTO.cs`

### 3.3 Implementaciones de Interactores (OCR.Application)

- [x] **3.3.1** Crear `AuthInteractor`

  - Proyecto: `OCR.Application/Implementaciones/AuthInteractor.cs`
  - Descripción: Implementar IAuthInteractor

- [x] **3.3.2** Crear `UsuarioInteractor`

  - Proyecto: `OCR.Application/Implementaciones/UsuarioInteractor.cs`
  - Descripción: Implementar IUsuarioInteractor

- [x] **3.3.2.1** ✅ **SOLUCIONADO: Registro de Usuarios con Asignación Automática de Roles y Tenants**

  - **Problema**: Los usuarios se creaban sin relaciones con roles ni tenants
  - **Solución**: Implementado método `CreateUsuarioConRolesYTenant` en `UsuarioInteractor`
  - **Archivos modificados**:
    - `OCR.Application/Interfaces/IUsuarioInteractor.cs` - Nuevo método
    - `OCR.Application/Implementaciones/UsuarioInteractor.cs` - Implementación completa
    - `OCR.WebAPI/Controllers/UsuariosController.cs` - Lógica mejorada con contexto de tenant
    - `OCR.WebAPI/Controllers/RolesController.cs` - Endpoint `/available` agregado
    - `OCR.UnitTests/Application/UsuarioInteractorTests.cs` - Pruebas actualizadas
  - **Características**:
    - ✅ Asignación automática de roles especificados desde frontend
    - ✅ Asignación automática de tenant del contexto de usuario autenticado
    - ✅ Rol por defecto `USUARIO_OPERADOR` si no se especifican roles
    - ✅ Validaciones robustas (email único, tenant activo, roles existentes)
    - ✅ Transacciones atómicas con UnitOfWork
    - ✅ 69 pruebas unitarias pasando sin regresiones
  - **Documentación**: `SOLUCION_REGISTRO_USUARIOS.md`

- [x] **3.3.3** Crear `RolInteractor`

  - Proyecto: `OCR.Application/Implementaciones/RolInteractor.cs`
  - Descripción: Implementar IRolInteractor

- [x] **3.3.4** Actualizar `TenantInteractor` existente

  - Proyecto: `OCR.Application/Implementaciones/TenantInteractor.cs`
  - Descripción: Ampliar funcionalidad

- [x] **3.3.5** Crear `PermisoInteractor`
  - Proyecto: `OCR.Application/Implementaciones/PermisoInteractor.cs`
  - Descripción: Implementar IPermisoInteractor

## Fase 4: API y Middleware

### 4.0 Middleware de Autenticación y Tenant (OCR.WebAPI)

- [x] **4.0.1** Crear `TenantMiddleware`

  - Proyecto: `OCR.WebAPI/Middleware/TenantMiddleware.cs`
  - Descripción: Extraer y configurar TenantId del token JWT
  - **Implementado**: Middleware completo con logging, manejo de errores y extensiones

- [x] **4.0.2** Configurar JWT en `Program.cs`
  - Proyecto: `OCR.WebAPI/Program.cs`
  - Descripción: Configurar autenticación JWT y políticas de autorización
  - **Implementado**: Autenticación JWT, políticas de autorización jerárquicas, eventos de logging
  - **Archivos actualizados**:
    - `OCR.WebAPI/Program.cs` - Configuración completa de JWT y políticas
    - `OCR.WebAPI/appsettings.json` - Configuración JWT y email
    - `OCR.WebAPI/appsettings.Development.json` - Configuración para desarrollo
    - `OCR.WebAPI/Controllers/AuthController.cs` - Controlador actualizado con JWT
    - `OCR.WebAPI/Extensions/HttpContextExtensions.cs` - Extensiones para facilitar acceso
    - `MIDDLEWARE_JWT_DOCUMENTATION.md` - Documentación completa
    - `README.md` - Documentación actualizada

### 4.1 Configuración del Contexto (OCR.Infrastucture)

- [x] **4.1.1** Actualizar `OCRContext` para incluir nuevas entidades
- Proyecto: `OCR.Infrastucture/DataContext/OCRContext.cs`
- Descripción: Registrar DbSets para Usuario, Rol, Permiso, etc.
- **Implementado**: Todos los DbSets registrados correctamente
- [x] **4.1.2** Implementar configuración de entidades en `OnModelCreating`
- Proyecto: `OCR.Infrastucture/DataContext/OCRContext.cs`
- Descripción: Configurar relaciones, claves primarias y restricciones
- **Implementado**: Configuración completa con:
- Configuración detallada de todas las entidades
- Relaciones y claves foráneas
- Índices únicos y compuestos para rendimiento
- Filtros globales para multitenancy
- TenantContextService para gestión de contexto
- Aplicación automática de TenantId en SaveChanges
- Middleware actualizado para usar el nuevo servicio
- **Archivos creados/actualizados**:
- `OCR.Infrastucture/DataContext/OCRContext.cs`
- Configuración completa
- `OCR.Infrastucture/Services/TenantContextService.cs`
- Servicio de contexto
- `OCR.Infrastucture/Extensions/ServiceCollectionExtensions.cs`
- Extensiones de registro
- `OCR.WebAPI/Middleware/TenantMiddleware.cs`
- Middleware actualizado
- `OCR.Infrastucture/CONTEXT_MIGRATION_GUIDE.md` - Guía de migración

### 4.2 Controladores de API (OCR.WebAPI)

- [x] **4.2.1** Crear `AuthController`

  - Proyecto: `OCR.WebAPI/Controllers/AuthController.cs`
  - Endpoints: Login, Registro, ValidarToken

- [x] **4.2.2** Crear `UsuariosController`

  - Proyecto: `OCR.WebAPI/Controllers/UsuariosController.cs`
  - Endpoints: CRUD de usuarios, asignación de roles

- [x] **4.2.3** Crear `RolesController`

  - Proyecto: `OCR.WebAPI/Controllers/RolesController.cs`
  - Endpoints: CRUD de roles, asignación de permisos

- [x] **4.2.4** Actualizar `TenantController`

  - Proyecto: `OCR.WebAPI/Controllers/TenantController.cs`
  - Descripción: Ampliar funcionalidad para registrar tenants con administrador

- [x] **4.2.5** si hace falta implementar o actualizar algun controller para alguna Entidad, crea o actualiza según sea el caso.

### 4.3 Configuración de Seguridad

- [x] **4.3.1** Actualizar `appsettings.json` con configuración JWT

  - Proyecto: `OCR.WebAPI/appsettings.json`
  - Descripción: Agregar sección para JWT, configuración de token
  - **Implementado**: Configuración JWT completa en appsettings.json y appsettings.Development.json

- [x] **4.3.2** Implementar políticas de autorización basadas en roles
  - Proyecto: `OCR.WebAPI/Program.cs`
  - Descripción: Definir políticas para distintos roles
  - **Implementado**: Políticas jerárquicas AdminSistema, AdminTenant, Usuario y RequiresTenant

## Fase 5: Frontend - Cliente Blazor WASM

### 5.1 Servicios de Cliente (OCR.ClientWASM)

- [x] **5.1.1** Crear interfaz `IAuthService`
- Proyecto: `OCR.ClientWASM/Services/IAuthService.cs`
- Métodos: Login, Logout, GetCurrentUser, IsAuthenticated
- **Implementado**: Interfaz completa con eventos de cambio de estado
- [x] **5.1.2** Implementar `AuthService`
- Proyecto: `OCR.ClientWASM/Services/AuthService.cs`
- Descripción: Implementar IAuthService
- **Implementado**: Servicio completo con gestión de tokens, localStorage y HttpClient
- [x] **5.1.3** Crear `HttpClientAuthorizationHandler`
- Proyecto: `OCR.ClientWASM/Services/HttpClientAuthorizationHandler.cs`
- Descripción: Interceptor para agregar token JWT a solicitudes
- **Implementado**: DelegatingHandler que añade automáticamente el token JWT
- [x] **5.1.4** Crear `CustomAuthStateProvider`
- Proyecto: `OCR.ClientWASM/Services/CustomAuthStateProvider.cs`
- Descripción: AuthenticationStateProvider personalizado para JWT
- **Implementado**: Provider con decodificación JWT y gestión de claims
- [x] **5.1.5** Crear interfaces e implementaciones para otros servicios
- Proyecto: `OCR.ClientWASM/Services/IUsuarioService.cs` y `UsuarioService.cs`
- Proyecto: `OCR.ClientWASM/Services/ITenantService.cs` y `TenantService.cs`
- **Implementado**: Servicios completos para gestión de usuarios y tenants

### 5.2 Modelos y DTOs del Cliente (OCR.ClientWASM)

- [x] **5.2.1** Crear modelos para autenticación

  - Proyecto: `OCR.ClientWASM/Models/LoginRequest.cs`
  - Proyecto: `OCR.ClientWASM/Models/RegistroTenantModel.cs`
  - Proyecto: `OCR.ClientWASM/Models/RegistroUsuarioModel.cs`

- [x] **5.2.2** Crear modelos para entidades
  - Proyecto: `OCR.ClientWASM/Models/UsuarioDTO.cs`
  - Proyecto: `OCR.ClientWASM/Models/TenantDTO.cs`
  - Proyecto: `OCR.ClientWASM/Models/RolDTO.cs`

### 5.3 Componentes de UI (OCR.ClientWASM)

- [x] **5.3.1** Crear `LoginForm` component

  - Proyecto: `OCR.ClientWASM/Components/Auth/LoginForm.razor`
  - Descripción: Formulario de inicio de sesión

- [x] **5.3.2** Crear página de Login

  - Proyecto: `OCR.ClientWASM/Pages/Login.razor`
  - Descripción: Página de login para usuarios

- [x] **5.3.3** Crear `RegistroTenantForm` component

  - Proyecto: `OCR.ClientWASM/Components/Auth/RegistroTenantForm.razor`
  - Descripción: Formulario para registrar nuevo tenant

- [x] **5.3.4** Crear página de Registro de Tenant

  - Proyecto: `OCR.ClientWASM/Pages/RegistroTenant.razor`
  - Descripción: Página para registro de tenant con admin

- [x] **5.3.5** Crear `RegistroUsuarioForm` component

  - Proyecto: `OCR.ClientWASM/Components/Auth/RegistroUsuarioForm.razor`
  - Descripción: Formulario para registrar usuario

- [x] **5.3.6** Crear página de Registro de Usuario
  - Proyecto: `OCR.ClientWASM/Pages/RegistroUsuario.razor`
  - Descripción: Página para registro de usuarios por admin

### 5.4 Gestión de Tenant y Usuarios (OCR.ClientWASM)

- [x] **5.4.1** Crear páginas de gestión de tenants

  - Proyecto: `OCR.ClientWASM/Pages/Tenants/Index.razor`
  - Proyecto: `OCR.ClientWASM/Pages/Tenants/Create.razor`
  - Proyecto: `OCR.ClientWASM/Pages/Tenants/Edit.razor`

- [x] **5.4.2** Crear páginas de gestión de usuarios

  - Proyecto: `OCR.ClientWASM/Pages/Usuarios/Index.razor`
  - Proyecto: `OCR.ClientWASM/Pages/Usuarios/Create.razor`
  - Proyecto: `OCR.ClientWASM/Pages/Usuarios/Edit.razor`

- [x] **5.4.3** Actualizar componentes de layout para mostrar información de usuario
  - Proyecto: `OCR.ClientWASM/Components/Layout/MainLayout.razor`
  - Proyecto: `OCR.ClientWASM/Components/Layout/NavMenu.razor`

### 5.5 Configuración de la aplicación cliente

- [x] **5.5.1** Actualizar `Program.cs` para servicios de autenticación
  - Proyecto: `OCR.ClientWASM/Program.cs`
  - Descripción: Registrar servicios de autenticación y HTTP
  - **Implementado**: Configuración completa con AuthStateProvider, servicios y HttpClient
- [x] **5.5.2** Configurar autorización en rutas
- Proyecto: `OCR.ClientWASM/Components/Routes.razor`
- Descripción: Agregar AuthorizeRouteView
- **Implementado**: AuthorizeRouteView con manejo de estados de autorización
- [x] **5.5.3** Actualizar layout principal
- Proyecto: `OCR.ClientWASM/Components/Layout/MainLayout.razor`
- Descripción: Mostrar información de usuario y logout
- **Implementado**: Layout con dropdown de usuario y funcionalidad de logout
- [x] **5.5.4** Crear componente RedirectToLogin
- Proyecto: `OCR.ClientWASM/Components/Auth/RedirectToLogin.razor`
- Descripción: Redirección automática para usuarios no autenticados
- **Implementado**: Componente con manejo de URL de retorno
- [x] **5.5.5** Actualizar página de Login
- Proyecto: `OCR.ClientWASM/Components/Pages/Login.razor`
- Descripción: Integrar con AuthService
- **Implementado**: Login funcional con AuthService y redirección

## Fase 6: Pruebas e Integración

### 6.1 Pruebas de Backend

- [ ] **6.1.1** Probar flujo de autenticación

  - Descripción: Verificar registro, login y validación de token

- [ ] **6.1.2** Probar filtrado por tenant

  - Descripción: Confirmar que las consultas filtran por tenant correctamente

- [ ] **6.1.3** Probar autorización basada en roles
  - Descripción: Verificar permisos para diferentes tipos de usuario

### 6.2 Pruebas de Frontend

- [ ] **6.2.1** Probar flujos de registro e inicio de sesión

  - Descripción: Verificar formularios y redirecciones

- [ ] **6.2.2** Probar manejo de tokens JWT

  - Descripción: Verificar almacenamiento y renovación de tokens

- [ ] **6.2.3** Probar navegación y acceso condicionado por roles
  - Descripción: Verificar que elementos de UI se muestran/ocultan según rol

### 6.3 Documentación

- [ ] **6.3.1** Actualizar README.md con información sobre autenticación todas las tareas de este documento implementadas

  - Proyecto: `README.md`
  - Descripción: Documentar el sistema de autenticación y multitenancy

- [ ] **6.3.2** Documentar procesos de despliegue y configuración
  - Proyecto: `README.md`
  - Descripción: Pasos para configurar autenticación en entornos de despliegue

## Notas Importantes

- Las tareas están organizadas para mantener la aplicación funcional durante todo el desarrollo
- Es recomendable crear ramas separadas para cada fase o grupo de tareas relacionadas
- Después de cada fase, verificar que la aplicación sigue funcionando correctamente
- Las pruebas están incluidas como tareas separadas pero es recomendable hacer pruebas continuas
