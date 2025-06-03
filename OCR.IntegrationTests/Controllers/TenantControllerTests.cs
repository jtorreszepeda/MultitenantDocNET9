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
    public class TenantControllerTests : IntegrationTestBase
    {
        private readonly Fixture _fixture;

        public TenantControllerTests(CustomWebApplicationFactory factory) : base(factory)
        {
            _fixture = new Fixture();
        }

        protected override void SeedTestData(OCRContext context)
        {
            // Crear datos de prueba
            var tenant1 = new Tenant
            {
                Id = 1,
                Clave = "TENANT_1",
                Nombre = "Tenant Uno",
                Descripcion = "Primer tenant de prueba",
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            var tenant2 = new Tenant
            {
                Id = 2,
                Clave = "TENANT_2",
                Nombre = "Tenant Dos",
                Descripcion = "Segundo tenant de prueba",
                Activo = false,
                FechaCreacion = DateTime.UtcNow
            };

            var usuario = new Usuario
            {
                Id = 1,
                Email = "admin@test.com",
                PasswordHash = "hashedpassword",
                PasswordSalt = "salt",
                Nombre = "Admin",
                Apellido = "Sistema",
                Activo = true
            };

            var rol = new Rol
            {
                Id = 1,
                Clave = "ADMIN_SISTEMA",
                Nombre = "Administrador Sistema",
                Descripcion = "Administrador del sistema"
            };

            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = usuario.Id,
                TenantId = tenant1.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            var usuarioRol = new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = rol.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            context.Tenants.Add(tenant1);
            context.Tenants.Add(tenant2);
            context.Usuarios.Add(usuario);
            context.Roles.Add(rol);
            context.UsuariosTenant.Add(usuarioTenant);
            context.UsuariosRoles.Add(usuarioRol);
            context.SaveChanges();
        }

        [Fact]
        public async Task GetTenants_Should_Return_Unauthorized_When_No_Token()
        {
            // Act
            var response = await _client.GetAsync("/api/tenant");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetTenants_Should_Return_Tenants_When_Authenticated()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeEmpty();
            content.Should().Contain("TENANT_1");
            content.Should().Contain("TENANT_2");
        }

        [Fact]
        public async Task GetActiveTenants_Should_Return_Only_Active_Tenants()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant/activos");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("TENANT_1");
            content.Should().NotContain("TENANT_2"); // Este está inactivo
        }

        [Fact]
        public async Task GetTenant_Should_Return_Tenant_When_Exists()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("TENANT_1");
            content.Should().Contain("Tenant Uno");
        }

        [Fact]
        public async Task GetTenant_Should_Return_NotFound_When_Not_Exists()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CreateTenant_Should_Return_BadRequest_When_Clave_Is_Empty()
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
                Clave = "",
                Nombre = "Nuevo Tenant",
                Descripcion = "Descripción del nuevo tenant"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/tenant", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateTenant_Should_Create_Tenant_Successfully()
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
                Clave = "NEW_TENANT",
                Nombre = "Nuevo Tenant",
                Descripcion = "Descripción del nuevo tenant"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/tenant", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("NEW_TENANT");
            responseContent.Should().Contain("Nuevo Tenant");
        }

        [Fact]
        public async Task UpdateTenant_Should_Update_Tenant_Successfully()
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
                Id = 1,
                Clave = "TENANT_1",
                Nombre = "Tenant Uno Actualizado",
                Descripcion = "Descripción actualizada",
                Activo = true
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PutAsync("/api/tenant/1", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("Tenant Uno Actualizado");
        }

        [Fact]
        public async Task DeleteTenant_Should_Delete_Tenant_Successfully()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.DeleteAsync("/api/tenant/2");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task RegistrarTenantConAdmin_Should_Create_Tenant_And_Admin_Successfully()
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
                TenantNombre = "Nuevo Tenant Con Admin",
                TenantClave = "TENANT_ADMIN",
                TenantDescripcion = "Tenant con administrador",
                AdminNombre = "Admin",
                AdminApellido = "Nuevo",
                AdminEmail = "admin.nuevo@test.com",
                AdminPassword = "password123"
            };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/tenant/registrar-con-admin", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("TENANT_ADMIN");
            responseContent.Should().Contain("Nuevo Tenant Con Admin");
        }

        [Fact]
        public async Task VerificarTenantActivo_Should_Return_True_When_Tenant_Is_Active()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant/1/verificar-activo");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("true");
        }

        [Fact]
        public async Task VerificarTenantActivo_Should_Return_False_When_Tenant_Is_Inactive()
        {
            // Arrange
            await ExecuteDbContextAsync(async context =>
            {
                SeedTestData(context);
            });

            var token = await GetValidJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/tenant/2/verificar-activo");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("false");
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