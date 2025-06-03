using AutoFixture;
using FluentAssertions;
using Moq;
using OCR.Application;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.UnitTests.Application
{
    public class TenantInteractorTests
    {
        private readonly Mock<ITenantRepository> _mockTenantRepository;
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IRolRepository> _mockRolRepository;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly TenantInteractor _tenantInteractor;
        private readonly Fixture _fixture;

        public TenantInteractorTests()
        {
            _mockTenantRepository = new Mock<ITenantRepository>();
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockRolRepository = new Mock<IRolRepository>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _tenantInteractor = new TenantInteractor(
                _mockTenantRepository.Object,
                _mockUsuarioRepository.Object,
                _mockRolRepository.Object,
                _mockPasswordHasher.Object,
                _mockUnitOfWork.Object);
            _fixture = new Fixture();

            // Configurar AutoFixture para manejar referencias circulares
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Fact]
        public async Task CreateTenant_Should_Create_Tenant_Successfully()
        {
            // Arrange
            var tenant = _fixture.Create<Tenant>();

            // Act
            await _tenantInteractor.CreateTenant(tenant);

            // Assert
            _mockTenantRepository.Verify(x => x.CreateTenant(It.IsAny<Tenant>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public void GetTenantById_Should_Return_Tenant_When_Exists()
        {
            // Arrange
            var tenantId = _fixture.Create<int>();
            var expectedTenant = _fixture.Create<Tenant>();

            _mockTenantRepository
                .Setup(x => x.GetTenantById(tenantId))
                .Returns(expectedTenant);

            // Act
            var result = _tenantInteractor.GetTenantById(tenantId);

            // Assert
            result.Should().Be(expectedTenant);
            _mockTenantRepository.Verify(x => x.GetTenantById(tenantId), Times.Once);
        }

        [Fact]
        public void GetTenantById_Should_Return_Null_When_Not_Exists()
        {
            // Arrange
            var tenantId = _fixture.Create<int>();

            _mockTenantRepository
                .Setup(x => x.GetTenantById(tenantId))
                .Returns((Tenant?)null);

            // Act
            var result = _tenantInteractor.GetTenantById(tenantId);

            // Assert
            result.Should().BeNull();
            _mockTenantRepository.Verify(x => x.GetTenantById(tenantId), Times.Once);
        }

        [Fact]
        public void GetTenantByClave_Should_Return_Tenant_When_Exists()
        {
            // Arrange
            var clave = "TEST_TENANT";
            var expectedTenant = _fixture.Create<Tenant>();

            _mockTenantRepository
                .Setup(x => x.GetTenantByClave(clave))
                .Returns(expectedTenant);

            // Act
            var result = _tenantInteractor.GetTenantByClave(clave);

            // Assert
            result.Should().Be(expectedTenant);
            _mockTenantRepository.Verify(x => x.GetTenantByClave(clave), Times.Once);
        }

        [Fact]
        public void GetTenants_Should_Return_All_Tenants()
        {
            // Arrange
            var expectedTenants = _fixture.CreateMany<Tenant>(5).ToList();

            _mockTenantRepository
                .Setup(x => x.GetTenants())
                .Returns(expectedTenants);

            // Act
            var result = _tenantInteractor.GetTenants();

            // Assert
            result.Should().BeEquivalentTo(expectedTenants);
            _mockTenantRepository.Verify(x => x.GetTenants(), Times.Once);
        }

        [Fact]
        public void GetActiveTenants_Should_Return_Only_Active_Tenants()
        {
            // Arrange
            var expectedTenants = _fixture.CreateMany<Tenant>(3).ToList();

            _mockTenantRepository
                .Setup(x => x.GetActiveTenants())
                .Returns(expectedTenants);

            // Act
            var result = _tenantInteractor.GetActiveTenants();

            // Assert
            result.Should().BeEquivalentTo(expectedTenants);
            _mockTenantRepository.Verify(x => x.GetActiveTenants(), Times.Once);
        }

        [Fact]
        public async Task UpdateTenant_Should_Update_Tenant_Successfully()
        {
            // Arrange
            var tenant = _fixture.Create<Tenant>();

            // Act
            await _tenantInteractor.UpdateTenant(tenant);

            // Assert
            _mockTenantRepository.Verify(x => x.UpdateTenant(It.IsAny<Tenant>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteTenant_Should_Delete_Tenant_Successfully()
        {
            // Arrange
            var tenantId = _fixture.Create<int>();

            // Act
            await _tenantInteractor.DeleteTenant(tenantId);

            // Assert
            _mockTenantRepository.Verify(x => x.DeleteTenant(tenantId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task VerificarTenantActivo_Should_Return_Repository_Result()
        {
            // Arrange
            var tenantId = _fixture.Create<int>();
            var expectedResult = _fixture.Create<bool>();

            _mockTenantRepository
                .Setup(x => x.VerificarTenantActivo(tenantId))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _tenantInteractor.VerificarTenantActivo(tenantId);

            // Assert
            result.Should().Be(expectedResult);
            _mockTenantRepository.Verify(x => x.VerificarTenantActivo(tenantId), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetTenantByClave_Should_Handle_Invalid_Clave(string invalidClave)
        {
            // Arrange
            _mockTenantRepository
                .Setup(x => x.GetTenantByClave(invalidClave))
                .Returns((Tenant?)null);

            // Act
            var result = _tenantInteractor.GetTenantByClave(invalidClave);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task RegistrarTenantConAdmin_Should_Create_Tenant_And_Admin_Successfully()
        {
            // Arrange
            var tenantNombre = "Test Tenant";
            var tenantClave = "TEST_TENANT";
            var tenantDescripcion = "Descripción de prueba";
            var adminNombre = "Admin";
            var adminApellido = "Test";
            var adminEmail = "admin@test.com";
            var adminPassword = "password123";
            var rol = _fixture.Create<Rol>();
            var passwordHash = "hashedPassword";
            var passwordSalt = "salt";

            _mockTenantRepository
                .Setup(x => x.GetTenantByClave(tenantClave))
                .Returns((Tenant?)null);

            _mockUsuarioRepository
                .Setup(x => x.GetUsuarioByEmailAsync(adminEmail))
                .ReturnsAsync((Usuario?)null);

            _mockRolRepository
                .Setup(x => x.GetRolByClaveAsync("ADMIN_TENANT"))
                .ReturnsAsync(rol);

            _mockPasswordHasher
                .Setup(x => x.HashPassword(adminPassword))
                .Returns((passwordHash, passwordSalt));

            // Act
            var result = await _tenantInteractor.RegistrarTenantConAdmin(
                tenantNombre, tenantClave, tenantDescripcion,
                adminNombre, adminApellido, adminEmail, adminPassword);

            // Assert
            result.Should().NotBeNull();
            result.Nombre.Should().Be(tenantNombre);
            result.Clave.Should().Be(tenantClave);
            _mockTenantRepository.Verify(x => x.CreateTenant(It.IsAny<Tenant>()), Times.Once);
            _mockUsuarioRepository.Verify(x => x.CreateUsuarioAsync(It.IsAny<Usuario>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.AtLeastOnce);
        }
    }
}