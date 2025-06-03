using AutoFixture;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using OCR.Domain.Entities;
using OCR.Infrastucture.DataContext;
using OCR.IntegrationTests.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace OCR.IntegrationTests.Controllers
{
    public class UsuariosControllerTests : IntegrationTestBase
    {
        private readonly Fixture _fixture;

        public UsuariosControllerTests(CustomWebApplicationFactory factory) : base(factory)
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
                Email = "admin@test.com",
                PasswordHash = "hashedpassword",
                PasswordSalt = "salt",
                Nombre = "Admin",
                Apellido = "Test",
                Activo = true
            };

            var usuarioRegular = new Usuario
            {
                Id = 2,
                Email = "user@test.com",
                PasswordHash = "hashedpassword",
                PasswordSalt = "salt",
                Nombre = "Usuario",
                Apellido = "Regular",
                Activo = true
            };

            var rol = new Rol
            {
                Id = 1,
                Clave = "ADMIN_TENANT",
                Nombre = "Administrador Tenant",
                Descripcion = "Administrador de tenant"
            };

            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = usuario.Id,
                TenantId = tenant.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            var usuarioTenant2 = new UsuarioTenant
            {
                UsuarioId = usuarioRegular.Id,
                TenantId = tenant.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            var usuarioRol = new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = rol.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            context.Tenants.Add(tenant);
            context.Usuarios.Add(usuario);
            context.Usuarios.Add(usuarioRegular);
            context.Roles.Add(rol);
            context.UsuariosTenant.Add(usuarioTenant);
            context.UsuariosTenant.Add(usuarioTenant2);
            context.UsuariosRoles.Add(usuarioRol);
            context.SaveChanges();
        }

        [Fact]
        public async Task GetUsuarios_Should_Return_Unauthorized_When_No_Token()
        {
            // Act
            var response = await _client.GetAsync("/api/usuarios");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetUsuarios_Should_Return_Users_When_Authenticated()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/usuarios");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetUsuario_Should_Return_User_When_Exists()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/usuarios/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("admin@test.com");
        }

        [Fact]
        public async Task GetUsuario_Should_Return_NotFound_When_Not_Exists()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/usuarios/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CreateUsuario_Should_Return_BadRequest_When_Email_Is_Empty()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new
            {
                Email = "",
                Nombre = "Test",
                Apellido = "User",
                Password = "password123"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/usuarios", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateUsuario_Should_Create_User_Successfully()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new
            {
                Email = "newuser@test.com",
                Nombre = "New",
                Apellido = "User",
                Password = "password123"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/usuarios", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("newuser@test.com");
        }

        [Fact]
        public async Task UpdateUsuario_Should_Update_User_Successfully()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new
            {
                Id = 2,
                Email = "user@test.com",
                Nombre = "Usuario Actualizado",
                Apellido = "Regular",
                Activo = true
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PutAsync("/api/usuarios/2", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("Usuario Actualizado");
        }

        [Fact]
        public async Task DeleteUsuario_Should_Delete_User_Successfully()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.DeleteAsync("/api/usuarios/2");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task AsignarRol_Should_Assign_Role_Successfully()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var request = new
            {
                RolId = 1
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/usuarios/2/roles", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        private async Task<string> GetValidJwtToken()
        {
            // Simular login para obtener token válido
            var loginRequest = new
            {
                Email = "admin@test.com",
                Password = "password123"
            };

            var json = JsonConvert.SerializeObject(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Aquí deberías implementar la lógica para generar un token válido
            // Por simplicidad, retornamos un token mock
            return "mock-jwt-token";
        }
    }
} 