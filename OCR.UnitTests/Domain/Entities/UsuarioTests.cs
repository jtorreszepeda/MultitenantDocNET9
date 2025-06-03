using AutoFixture;
using FluentAssertions;
using OCR.Domain.Entities;

namespace OCR.UnitTests.Domain.Entities
{
    public class UsuarioTests
    {
        private readonly Fixture _fixture;

        public UsuarioTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void Usuario_Constructor_Should_Initialize_Collections()
        {
            // Act
            var usuario = new Usuario();

            // Assert
            usuario.UsuarioRoles.Should().NotBeNull();
            usuario.UsuarioTenants.Should().NotBeNull();
            usuario.UsuarioRoles.Should().BeEmpty();
            usuario.UsuarioTenants.Should().BeEmpty();
        }

        [Fact]
        public void Usuario_Constructor_Should_Set_Default_Values()
        {
            // Act
            var usuario = new Usuario();

            // Assert
            usuario.Activo.Should().BeTrue();
            usuario.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            usuario.FechaModificacion.Should().BeNull();
        }

        [Fact]
        public void Usuario_Properties_Should_Be_Settable()
        {
            // Arrange
            var usuario = new Usuario();
            var email = _fixture.Create<string>() + "@test.com";
            var passwordHash = _fixture.Create<string>();
            var passwordSalt = _fixture.Create<string>();
            var nombre = _fixture.Create<string>();
            var apellido = _fixture.Create<string>();
            var fechaModificacion = DateTime.UtcNow;

            // Act
            usuario.Email = email;
            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;
            usuario.Nombre = nombre;
            usuario.Apellido = apellido;
            usuario.Activo = false;
            usuario.FechaModificacion = fechaModificacion;

            // Assert
            usuario.Email.Should().Be(email);
            usuario.PasswordHash.Should().Be(passwordHash);
            usuario.PasswordSalt.Should().Be(passwordSalt);
            usuario.Nombre.Should().Be(nombre);
            usuario.Apellido.Should().Be(apellido);
            usuario.Activo.Should().BeFalse();
            usuario.FechaModificacion.Should().Be(fechaModificacion);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Usuario_Email_Should_Handle_Invalid_Values(string invalidEmail)
        {
            // Arrange
            var usuario = new Usuario();

            // Act & Assert - En un escenario real, esto podría lanzar una excepción
            // o ser validado por el dominio. Por ahora, solo verificamos que se asigne.
            usuario.Email = invalidEmail!;
            usuario.Email.Should().Be(invalidEmail);
        }

        [Fact]
        public void Usuario_Should_Allow_Adding_Roles()
        {
            // Arrange
            var usuario = new Usuario();
            var usuarioRol = new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = _fixture.Create<int>(),
                FechaAsignacion = DateTime.UtcNow
            };

            // Act
            usuario.UsuarioRoles.Add(usuarioRol);

            // Assert
            usuario.UsuarioRoles.Should().HaveCount(1);
            usuario.UsuarioRoles.Should().Contain(usuarioRol);
        }

        [Fact]
        public void Usuario_Should_Allow_Adding_Tenants()
        {
            // Arrange
            var usuario = new Usuario();
            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = usuario.Id,
                TenantId = _fixture.Create<int>(),
                FechaAsignacion = DateTime.UtcNow
            };

            // Act
            usuario.UsuarioTenants.Add(usuarioTenant);

            // Assert
            usuario.UsuarioTenants.Should().HaveCount(1);
            usuario.UsuarioTenants.Should().Contain(usuarioTenant);
        }
    }
} 