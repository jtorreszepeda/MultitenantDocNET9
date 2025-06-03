# Requerimientos de Paquetes NuGet - Proyecto OCR

Este documento detalla todos los paquetes NuGet necesarios para implementar autenticación, autorización y multitenancy en el proyecto OCR, organizados por proyecto y fase de implementación según el TodoList.md.

## Resumen por Proyecto

### OCR.Domain
- **Estado**: ✅ No requiere paquetes adicionales
- **Motivo**: Contiene únicamente entidades e interfaces del dominio

### OCR.Application  
- **Estado**: ✅ Solo requiere paquetes existentes
- **Paquetes necesarios**: 1

### OCR.Infrastructure
- **Estado**: ⚠️ Requiere paquetes adicionales para hash de contraseñas y email
- **Paquetes necesarios**: 2 adicionales

### OCR.WebAPI
- **Estado**: ⚠️ Requiere paquetes adicionales para autenticación JWT
- **Paquetes necesarios**: 2 adicionales

### OCR.ClientWASM
- **Estado**: ⚠️ Requiere paquetes adicionales para autenticación en el cliente
- **Paquetes necesarios**: 2 adicionales

---

## Detalle por Proyecto

### 1. OCR.Domain
```xml
<!-- NO REQUIERE PAQUETES ADICIONALES -->
<!-- Este proyecto mantiene la pureza del dominio sin dependencias externas -->
```

**Justificación**: 
- Contiene únicamente entidades de dominio e interfaces
- Mantiene la independencia de la capa de dominio según arquitectura hexagonal
- Las nuevas entidades (Usuario, Rol, Permiso, etc.) no requieren dependencias adicionales

**Tareas relacionadas del TodoList**:
- ✅ 1.1.1 - 1.1.7: Entidades de dominio (Usuario, Rol, Permiso, UsuarioRol, RolPermiso, UsuarioTenant)
- ✅ 1.2.1 - 1.2.5: Interfaces de repositorio (IUsuarioRepository, IRolRepository, IPermisoRepository, IAuthRepository)

---

### 2. OCR.Application
```xml
<PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" Version="9.0.5" />
<!-- ✅ YA INSTALADO - Para inyección de dependencias -->
```

**Justificación**:
- El paquete existente es suficiente para los interactores de autenticación
- Los DTOs y servicios de aplicación no requieren dependencias adicionales
- Mantiene la capa de aplicación limpia y enfocada en lógica de negocio

**Tareas relacionadas del TodoList**:
- ⏳ 3.1.1 - 3.1.3: Interfaces de aplicación (IAuthInteractor, IUsuarioInteractor, IRolInteractor)
- ⏳ 3.2.1 - 3.2.3: DTOs (Auth, Usuario, Rol)
- ⏳ 3.3.1 - 3.3.4: Implementaciones de interactores

---

### 3. OCR.Infrastructure

#### Paquetes Existentes:
```xml
<PackageReference Include="Microsoft.AspNetCore" Version="2.3.0" />
<!-- ⚠️ VERSIÓN OBSOLETA - Actualizar a 9.0.5 -->

<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="9.0.5" />
<!-- ✅ NECESARIO - Para autenticación JWT -->

<PackageReference Include="Microsoft.AspNetCore.Mvc.Core" Version="2.3.0" />
<!-- ⚠️ VERSIÓN OBSOLETA - Actualizar a 9.0.5 -->

<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.5" />
<!-- ✅ NECESARIO - Para acceso a datos -->

<PackageReference Include="Microsoft.EntityFrameworkCore.Relational" Version="9.0.5" />
<!-- ✅ NECESARIO - Para EF Core relacional -->

<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.5" />
<!-- ✅ NECESARIO - Para migraciones -->

<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="9.0.4" />
<!-- ✅ NECESARIO - Para PostgreSQL -->
```

#### Paquetes Adicionales Necesarios:
```xml
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<!-- ✅ NUEVO - Para hash seguro de contraseñas -->

<PackageReference Include="MailKit" Version="4.7.1.1" />
<!-- ✅ NUEVO - Para envío de emails (invitaciones y notificaciones) -->
```

**Justificación**:
- **BCrypt.Net-Next**: Implementación segura y moderna para hash de contraseñas con salt automático
- **MailKit**: Biblioteca robusta y moderna para SMTP, superior a SmtpClient obsoleto
- Las actualizaciones de versión aseguran compatibilidad con .NET 9

**Tareas relacionadas del TodoList**:
- ✅ 2.2.1 - 2.2.5: Repositorios (UsuarioRepository, RolRepository, PermisoRepository, AuthRepository)
- ✅ 2.3.1: PasswordHasher - Requiere BCrypt.Net-Next
- ✅ 2.3.2: JwtGenerator - Utiliza paquetes JWT existentes
- ✅ 2.3.3: EmailService - Requiere MailKit
- ⏳ 4.1.1 - 4.1.3: Configuración del contexto y filtros de tenant

---

### 4. OCR.WebAPI

#### Paquetes Existentes:
```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.5" />
<!-- ✅ NECESARIO - Para documentación API -->

<PackageReference Include="Swashbuckle.AspNetCore" Version="8.1.1" />
<!-- ✅ NECESARIO - Para Swagger UI -->
```

#### Paquetes Adicionales Necesarios:
```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="9.0.5" />
<!-- ✅ NUEVO - Para autenticación JWT en controllers -->

<PackageReference Include="Microsoft.AspNetCore.Authorization" Version="9.0.5" />
<!-- ✅ NUEVO - Para políticas de autorización basadas en roles -->
```

**Justificación**:
- **Microsoft.AspNetCore.Authentication.JwtBearer**: Middleware para validar tokens JWT en requests
- **Microsoft.AspNetCore.Authorization**: Políticas avanzadas de autorización por roles y claims
- Estos paquetes se integran perfectamente con el middleware de tenant

**Tareas relacionadas del TodoList**:
- ⏳ 4.0.1 - 4.0.2: Middleware de tenant y configuración JWT
- ⏳ 4.2.1 - 4.2.4: Controladores (AuthController, UsuariosController, RolesController)
- ⏳ 4.3.1 - 4.3.2: Configuración de seguridad y políticas

---

### 5. OCR.ClientWASM

#### Paquetes Existentes:
```xml
<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="9.0.5" />
<!-- ✅ NECESARIO - Para Blazor WASM -->

<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="9.0.5" />
<!-- ✅ NECESARIO - Para desarrollo -->

<PackageReference Include="Microsoft.Extensions.Http" Version="9.0.5" />
<!-- ✅ NECESARIO - Para HttpClient -->
```

#### Paquetes Adicionales Necesarios:
```xml
<PackageReference Include="Microsoft.AspNetCore.Components.Authorization" Version="9.0.5" />
<!-- 🆕 NUEVO - Para AuthenticationStateProvider y [Authorize] -->

<PackageReference Include="Blazored.LocalStorage" Version="4.5.0" />
<!-- 🆕 NUEVO - Para almacenamiento seguro de tokens JWT -->
```

**Justificación**:
- **Microsoft.AspNetCore.Components.Authorization**: Componente nativo para manejo de autenticación en Blazor
- **Blazored.LocalStorage**: Biblioteca popular y segura para localStorage, superior a IJSRuntime manual
- Ambos paquetes son estándar en aplicaciones Blazor con autenticación

**Tareas relacionadas del TodoList**:
- ⏳ 5.1.1 - 5.1.5: Servicios de cliente (AuthService, HttpClientAuthorizationHandler, CustomAuthStateProvider)
- ⏳ 5.2.1 - 5.2.2: Modelos y DTOs del cliente
- ⏳ 5.3.1 - 5.3.6: Componentes de UI (LoginForm, RegistroTenantForm, etc.)
- ⏳ 5.5.1 - 5.5.3: Configuración de la aplicación cliente

---

## Cronograma de Instalación por Fases

### Fase 1: Preparación del Dominio ✅
**Paquetes**: Ninguno requerido
- OCR.Domain mantiene pureza sin dependencias

### Fase 2: Infraestructura ⚠️
**Instalar inmediatamente**:
```bash
# En OCR.Infrastructure
dotnet add package BCrypt.Net-Next --version 4.0.3
dotnet add package MailKit --version 4.7.1.1

# Actualizar versiones obsoletas
dotnet add package Microsoft.AspNetCore --version 9.0.5
dotnet add package Microsoft.AspNetCore.Mvc.Core --version 9.0.5
```

### Fase 3: Capa de Aplicación ✅  
**Paquetes**: Los existentes son suficientes

### Fase 4: API y Middleware ⚠️
**Instalar antes de comenzar**:
```bash
# En OCR.WebAPI
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.5
dotnet add package Microsoft.AspNetCore.Authorization --version 9.0.5
```

### Fase 5: Frontend Blazor WASM ⚠️
**Instalar antes de comenzar**:
```bash
# En OCR.ClientWASM
dotnet add package Microsoft.AspNetCore.Components.Authorization --version 9.0.5
dotnet add package Blazored.LocalStorage --version 4.5.0
```

### Fase 6: Pruebas e Integración ✅
**Paquetes**: Los instalados en fases anteriores cubren las necesidades

---

## Verificación de Compatibilidad

### Versiones de .NET
- **Target Framework**: .NET 9.0 ✅
- **Compatibilidad**: Todos los paquetes son compatibles con .NET 9.0

### Arquitectura Hexagonal
- **Dominio**: Sin dependencias externas ✅
- **Aplicación**: Solo abstracciones de DI ✅  
- **Infraestructura**: Dependencias de implementación ✅
- **UI/API**: Dependencias de presentación ✅

### Consideraciones de Seguridad
- **BCrypt.Net-Next**: Algoritmo de hash seguro y moderno
- **JWT Bearer**: Estándar de la industria para autenticación
- **MailKit**: Biblioteca segura para SMTP
- **LocalStorage**: Manejo seguro de tokens en cliente

---

## Comandos de Instalación Rápida

```bash
# Ejecutar desde la raíz del proyecto

# OCR.Infrastructure
cd OCR.Infrastructure
dotnet add package BCrypt.Net-Next --version 4.0.3
dotnet add package MailKit --version 4.7.1.1
dotnet add package Microsoft.AspNetCore --version 9.0.5
dotnet add package Microsoft.AspNetCore.Mvc.Core --version 9.0.5

# OCR.WebAPI  
cd ../OCR.WebAPI
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.5
dotnet add package Microsoft.AspNetCore.Authorization --version 9.0.5

# OCR.ClientWASM
cd ../OCR.ClientWASM
dotnet add package Microsoft.AspNetCore.Components.Authorization --version 9.0.5
dotnet add package Blazored.LocalStorage --version 4.5.0

# Restaurar y verificar
cd ..
dotnet restore
dotnet build
```

---

## Resumen de Inversión de Paquetes

| Proyecto | Paquetes Actuales | Paquetes Nuevos | Total |
|----------|-------------------|-----------------|-------|
| OCR.Domain | 0 | 0 | 0 |
| OCR.Application | 1 | 0 | 1 |
| OCR.Infrastructure | 6 | 2 | 8 |
| OCR.WebAPI | 2 | 2 | 4 |
| OCR.ClientWASM | 3 | 2 | 5 |
| **TOTAL** | **12** | **6** | **18** |

**Impacto**: Adición de 6 paquetes estratégicos para funcionalidad de autenticación completa, manteniendo la arquitectura limpia y siguiendo las mejores prácticas de .NET 9.
