using AutoFixture;
using FluentAssertions;
using Moq;
using OCR.Application;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.UnitTests.Application
{
    public class UsuarioInteractorTests
    {
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UsuarioInteractor _usuarioInteractor;
        private readonly Fixture _fixture;

        public UsuarioInteractorTests()
        {
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _usuarioInteractor = new UsuarioInteractor(_mockUsuarioRepository.Object, _mockUnitOfWork.Object);
            _fixture = new Fixture();
            
            // Configurar AutoFixture para manejar referencias circulares
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Fact]
        public async Task CreateUsuario_Should_Create_User_Successfully()
        {
            // Arrange
            var usuario = _fixture.Create<Usuario>();

            // Act
            await _usuarioInteractor.CreateUsuario(usuario);

            // Assert
            _mockUsuarioRepository.Verify(x => x.CreateUsuario(It.IsAny<Usuario>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public void GetUsuarioById_Should_Return_User_When_Exists()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var expectedUsuario = _fixture.Create<Usuario>();
            
            _mockUsuarioRepository
                .Setup(x => x.GetUsuarioById(usuarioId))
                .Returns(expectedUsuario);

            // Act
            var result = _usuarioInteractor.GetUsuarioById(usuarioId);

            // Assert
            result.Should().Be(expectedUsuario);
            _mockUsuarioRepository.Verify(x => x.GetUsuarioById(usuarioId), Times.Once);
        }

        [Fact]
        public void GetUsuarioById_Should_Return_Null_When_Not_Exists()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            
            _mockUsuarioRepository
                .Setup(x => x.GetUsuarioById(usuarioId))
                .Returns((Usuario?)null);

            // Act
            var result = _usuarioInteractor.GetUsuarioById(usuarioId);

            // Assert
            result.Should().BeNull();
            _mockUsuarioRepository.Verify(x => x.GetUsuarioById(usuarioId), Times.Once);
        }

        [Fact]
        public void GetUsuarioByEmail_Should_Return_User_When_Exists()
        {
            // Arrange
            var email = "test@example.com";
            var expectedUsuario = _fixture.Create<Usuario>();
            
            _mockUsuarioRepository
                .Setup(x => x.GetUsuarioByEmail(email))
                .Returns(expectedUsuario);

            // Act
            var result = _usuarioInteractor.GetUsuarioByEmail(email);

            // Assert
            result.Should().Be(expectedUsuario);
            _mockUsuarioRepository.Verify(x => x.GetUsuarioByEmail(email), Times.Once);
        }

        [Fact]
        public async Task UpdateUsuario_Should_Update_User_Successfully()
        {
            // Arrange
            var usuario = _fixture.Create<Usuario>();

            // Act
            await _usuarioInteractor.UpdateUsuario(usuario);

            // Assert
            _mockUsuarioRepository.Verify(x => x.UpdateUsuario(It.IsAny<Usuario>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
            usuario.FechaModificacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task DeleteUsuario_Should_Delete_User_Successfully()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();

            // Act
            await _usuarioInteractor.DeleteUsuario(usuarioId);

            // Assert
            _mockUsuarioRepository.Verify(x => x.DeleteUsuario(usuarioId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task AsignarRol_Should_Assign_Role_Successfully()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var rolId = _fixture.Create<int>();

            // Act
            await _usuarioInteractor.AsignarRol(usuarioId, rolId);

            // Assert
            _mockUsuarioRepository.Verify(x => x.AsignarRolAUsuario(usuarioId, rolId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RemoverRol_Should_Remove_Role_Successfully()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var rolId = _fixture.Create<int>();

            // Act
            await _usuarioInteractor.RemoverRol(usuarioId, rolId);

            // Assert
            _mockUsuarioRepository.Verify(x => x.RemoverRolDeUsuario(usuarioId, rolId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ObtenerRolesUsuario_Should_Return_User_Roles()
        {
            // Arrange
            var usuarioId = _fixture.Create<int>();
            var expectedRoles = _fixture.CreateMany<Rol>(3).ToList();
            
            _mockUsuarioRepository
                .Setup(x => x.ObtenerRolesUsuario(usuarioId))
                .ReturnsAsync(expectedRoles);

            // Act
            var result = await _usuarioInteractor.ObtenerRolesUsuario(usuarioId);

            // Assert
            result.Should().BeEquivalentTo(expectedRoles);
            _mockUsuarioRepository.Verify(x => x.ObtenerRolesUsuario(usuarioId), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetUsuarioByEmail_Should_Handle_Invalid_Email(string invalidEmail)
        {
            // Arrange
            _mockUsuarioRepository
                .Setup(x => x.GetUsuarioByEmail(invalidEmail))
                .Returns((Usuario?)null);

            // Act
            var result = _usuarioInteractor.GetUsuarioByEmail(invalidEmail);

            // Assert
            result.Should().BeNull();
        }
    }
} 