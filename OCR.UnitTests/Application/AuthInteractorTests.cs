using AutoFixture;
using AutoFixture.Kernel;
using FluentAssertions;
using Moq;
using OCR.Application;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.UnitTests.Application
{
    public class AuthInteractorTests
    {
        private readonly Mock<IAuthRepository> _mockAuthRepository;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly AuthInteractor _authInteractor;
        private readonly Fixture _fixture;

        public AuthInteractorTests()
        {
            _mockAuthRepository = new Mock<IAuthRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _authInteractor = new AuthInteractor(_mockAuthRepository.Object, _mockUnitOfWork.Object);
            _fixture = new Fixture();
            
            // Configurar AutoFixture para manejar referencias circulares
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Fact]
        public async Task Login_Should_Return_Usuario_When_Credentials_Are_Valid()
        {
            // Arrange
            var email = "test@example.com";
            var password = "password123";
            var expectedUsuario = _fixture.Create<Usuario>();
            
            _mockAuthRepository
                .Setup(x => x.ValidarCredenciales(email, password))
                .ReturnsAsync(expectedUsuario);

            // Act
            var result = await _authInteractor.Login(email, password);

            // Assert
            result.Should().Be(expectedUsuario);
            _mockAuthRepository.Verify(x => x.ValidarCredenciales(email, password), Times.Once);
        }

        [Fact]
        public async Task ValidarToken_Should_Return_True_When_User_Is_In_Tenant()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var tenantId = _fixture.Create<int>();
            
            _mockAuthRepository
                .Setup(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId))
                .ReturnsAsync(true);

            // Act
            var result = await _authInteractor.ValidarToken(usuarioId, tenantId);

            // Assert
            result.Should().BeTrue();
            _mockAuthRepository.Verify(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId), Times.Once);
        }

        [Fact]
        public async Task ValidarToken_Should_Return_False_When_User_Is_Not_In_Tenant()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var tenantId = _fixture.Create<int>();
            
            _mockAuthRepository
                .Setup(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId))
                .ReturnsAsync(false);

            // Act
            var result = await _authInteractor.ValidarToken(usuarioId, tenantId);

            // Assert
            result.Should().BeFalse();
            _mockAuthRepository.Verify(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId), Times.Once);
        }

        [Fact]
        public async Task ObtenerRolesUsuario_Should_Return_User_Roles()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var expectedRoles = _fixture.CreateMany<Rol>(3).ToList();
            
            _mockAuthRepository
                .Setup(x => x.ObtenerRolesUsuario(usuarioId))
                .ReturnsAsync(expectedRoles);

            // Act
            var result = await _authInteractor.ObtenerRolesUsuario(usuarioId);

            // Assert
            result.Should().BeEquivalentTo(expectedRoles);
            _mockAuthRepository.Verify(x => x.ObtenerRolesUsuario(usuarioId), Times.Once);
        }

        [Fact]
        public async Task ObtenerPermisosUsuario_Should_Return_User_Permissions()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var expectedPermisos = _fixture.CreateMany<Permiso>(5).ToList();
            
            _mockAuthRepository
                .Setup(x => x.ObtenerPermisosUsuario(usuarioId))
                .ReturnsAsync(expectedPermisos);

            // Act
            var result = await _authInteractor.ObtenerPermisosUsuario(usuarioId);

            // Assert
            result.Should().BeEquivalentTo(expectedPermisos);
            _mockAuthRepository.Verify(x => x.ObtenerPermisosUsuario(usuarioId), Times.Once);
        }

        [Fact]
        public async Task ObtenerTenantsUsuario_Should_Return_User_Tenants()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var expectedTenants = _fixture.CreateMany<Tenant>(2).ToList();
            
            _mockAuthRepository
                .Setup(x => x.ObtenerTenantsUsuario(usuarioId))
                .ReturnsAsync(expectedTenants);

            // Act
            var result = await _authInteractor.ObtenerTenantsUsuario(usuarioId);

            // Assert
            result.Should().BeEquivalentTo(expectedTenants);
            _mockAuthRepository.Verify(x => x.ObtenerTenantsUsuario(usuarioId), Times.Once);
        }

        [Fact]
        public async Task VerificarPermisoUsuario_Should_Return_True_When_User_Has_Permission()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var clavePermiso = "READ_DOCUMENTS";
            
            _mockAuthRepository
                .Setup(x => x.VerificarPermisoUsuario(usuarioId, clavePermiso))
                .ReturnsAsync(true);

            // Act
            var result = await _authInteractor.VerificarPermisoUsuario(usuarioId, clavePermiso);

            // Assert
            result.Should().BeTrue();
            _mockAuthRepository.Verify(x => x.VerificarPermisoUsuario(usuarioId, clavePermiso), Times.Once);
        }

        [Fact]
        public async Task VerificarPermisoUsuario_Should_Return_False_When_User_Does_Not_Have_Permission()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var clavePermiso = "DELETE_DOCUMENTS";
            
            _mockAuthRepository
                .Setup(x => x.VerificarPermisoUsuario(usuarioId, clavePermiso))
                .ReturnsAsync(false);

            // Act
            var result = await _authInteractor.VerificarPermisoUsuario(usuarioId, clavePermiso);

            // Assert
            result.Should().BeFalse();
            _mockAuthRepository.Verify(x => x.VerificarPermisoUsuario(usuarioId, clavePermiso), Times.Once);
        }

        [Fact]
        public async Task VerificarUsuarioEnTenant_Should_Return_Repository_Result()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var tenantId = _fixture.Create<int>();
            var expectedResult = _fixture.Create<bool>();
            
            _mockAuthRepository
                .Setup(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _authInteractor.VerificarUsuarioEnTenant(usuarioId, tenantId);

            // Assert
            result.Should().Be(expectedResult);
            _mockAuthRepository.Verify(x => x.VerificarUsuarioEnTenant(usuarioId, tenantId), Times.Once);
        }
    }
} 