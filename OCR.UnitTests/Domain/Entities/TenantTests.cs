using AutoFixture;
using FluentAssertions;
using OCR.Domain.Entities;

namespace OCR.UnitTests.Domain.Entities
{
    public class TenantTests
    {
        private readonly Fixture _fixture;

        public TenantTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void Tenant_Constructor_Should_Set_Default_Values()
        {
            // Act
            var tenant = new Tenant();

            // Assert
            tenant.Activo.Should().BeTrue();
            tenant.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            tenant.FechaModificacion.Should().BeNull();
        }

        [Fact]
        public void Tenant_Properties_Should_Be_Settable()
        {
            // Arrange
            var tenant = new Tenant();
            var clave = _fixture.Create<string>();
            var descripcion = _fixture.Create<string>();
            var nombre = _fixture.Create<string>();
            var informacionContacto = _fixture.Create<string>();
            var fechaModificacion = DateTime.UtcNow;

            // Act
            tenant.Clave = clave;
            tenant.Descripcion = descripcion;
            tenant.Nombre = nombre;
            tenant.InformacionContacto = informacionContacto;
            tenant.Activo = false;
            tenant.FechaModificacion = fechaModificacion;

            // Assert
            tenant.Clave.Should().Be(clave);
            tenant.Descripcion.Should().Be(descripcion);
            tenant.Nombre.Should().Be(nombre);
            tenant.InformacionContacto.Should().Be(informacionContacto);
            tenant.Activo.Should().BeFalse();
            tenant.FechaModificacion.Should().Be(fechaModificacion);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Tenant_Clave_Should_Handle_Invalid_Values(string invalidClave)
        {
            // Arrange
            var tenant = new Tenant();

            // Act
            tenant.Clave = invalidClave!;

            // Assert
            tenant.Clave.Should().Be(invalidClave);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Tenant_Nombre_Should_Handle_Invalid_Values(string invalidNombre)
        {
            // Arrange
            var tenant = new Tenant();

            // Act
            tenant.Nombre = invalidNombre!;

            // Assert
            tenant.Nombre.Should().Be(invalidNombre);
        }

        [Fact]
        public void Tenant_InformacionContacto_Should_Allow_Null()
        {
            // Arrange
            var tenant = new Tenant();

            // Act
            tenant.InformacionContacto = null;

            // Assert
            tenant.InformacionContacto.Should().BeNull();
        }

        [Fact]
        public void Tenant_Should_Allow_Valid_Data()
        {
            // Arrange & Act
            var tenant = new Tenant
            {
                Clave = "TENANT001",
                Nombre = "Empresa de Prueba",
                Descripcion = "Una empresa de prueba para testing",
                InformacionContacto = "contacto@empresa.com",
                Activo = true
            };

            // Assert
            tenant.Clave.Should().Be("TENANT001");
            tenant.Nombre.Should().Be("Empresa de Prueba");
            tenant.Descripcion.Should().Be("Una empresa de prueba para testing");
            tenant.InformacionContacto.Should().Be("contacto@empresa.com");
            tenant.Activo.Should().BeTrue();
        }
    }
} 