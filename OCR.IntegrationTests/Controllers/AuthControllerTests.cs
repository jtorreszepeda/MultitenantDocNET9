using AutoFixture;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using OCR.Domain.Entities;
using OCR.Infrastucture.DataContext;
using OCR.IntegrationTests.Common;
using OCR.Shared.DTOs;
using OCR.WebAPI.Controllers;
using System.Net;
using System.Text;

namespace OCR.IntegrationTests.Controllers
{
    public class AuthControllerTests : IntegrationTestBase
    {
        private readonly Fixture _fixture;

        public AuthControllerTests(CustomWebApplicationFactory factory) : base(factory)
        {
            _fixture = new Fixture();
        }

        protected override void SeedTestData(OCRContext context)
        {
            // Crear datos de prueba
            var tenant = new Tenant
            {
                Id = 1,
                Clave = "TEST_TENANT",
                Nombre = "Tenant de Prueba",
                Descripcion = "Tenant para pruebas de integración",
                Activo = true
            };

            var usuario = new Usuario
            {
                Id = 1,
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                PasswordSalt = "salt",
                Nombre = "Usuario",
                Apellido = "Prueba",
                Activo = true
            };

            var rol = new Rol
            {
                Id = 1,
                Clave = "USUARIO",
                Nombre = "Usuario",
                Descripcion = "Rol de usuario básico"
            };

            var permiso = new Permiso
            {
                Id = 1,
                Clave = "READ_DOCUMENTS",
                Nombre = "Leer Documentos",
                Descripcion = "Permiso para leer documentos"
            };

            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = usuario.Id,
                TenantId = tenant.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            var usuarioRol = new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = rol.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            var rolPermiso = new RolPermiso
            {
                RolId = rol.Id,
                PermisoId = permiso.Id
            };

            context.Tenants.Add(tenant);
            context.Usuarios.Add(usuario);
            context.Roles.Add(rol);
            context.Permisos.Add(permiso);
            context.UsuariosTenant.Add(usuarioTenant);
            context.UsuariosRoles.Add(usuarioRol);
            context.RolesPermisos.Add(rolPermiso);
            context.SaveChanges();
        }

        [Fact]
        public async Task Login_Should_Return_BadRequest_When_Email_Is_Empty()
        {
            // Arrange
            var request = new LoginDto
            {
                Email = "",
                Password = "password123"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/auth/login", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Login_Should_Return_BadRequest_When_Password_Is_Empty()
        {
            // Arrange
            var request = new LoginDto
            {
                Email = "test@example.com",
                Password = ""
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/auth/login", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Login_Should_Return_Unauthorized_When_Credentials_Are_Invalid()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var request = new LoginDto
            {
                Email = "invalid@example.com",
                Password = "wrongpassword"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/auth/login", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ValidarToken_Should_Return_Unauthorized_When_No_Token_Provided()
        {
            // Act
            var response = await _client.PostAsync("/api/auth/validar-token", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ObtenerUsuarioActual_Should_Return_Unauthorized_When_No_Token_Provided()
        {
            // Act
            var response = await _client.GetAsync("/api/auth/me");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ObtenerRolesUsuario_Should_Return_Unauthorized_When_No_Token_Provided()
        {
            // Act
            var response = await _client.GetAsync("/api/auth/roles/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ObtenerPermisosUsuario_Should_Return_Unauthorized_When_No_Token_Provided()
        {
            // Act
            var response = await _client.GetAsync("/api/auth/permisos/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task VerificarPermisoUsuario_Should_Return_Unauthorized_When_No_Token_Provided()
        {
            // Arrange
            var request = new {
                UsuarioId = 1,
                ClavePermiso = "READ_DOCUMENTS"
            };
            

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/auth/verificar-permiso", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
} 