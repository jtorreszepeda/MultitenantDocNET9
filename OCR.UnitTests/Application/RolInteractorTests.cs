using AutoFixture;
using FluentAssertions;
using Moq;
using OCR.Application;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;

namespace OCR.UnitTests.Application
{
    public class RolInteractorTests
    {
        private readonly Mock<IRolRepository> _mockRolRepository;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly RolInteractor _rolInteractor;
        private readonly Fixture _fixture;

        public RolInteractorTests()
        {
            _mockRolRepository = new Mock<IRolRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _rolInteractor = new RolInteractor(_mockRolRepository.Object, _mockUnitOfWork.Object);
            _fixture = new Fixture();
            
            // Configurar AutoFixture para manejar referencias circulares
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Fact]
        public async Task CreateRol_Should_Create_Role_Successfully()
        {
            // Arrange
            var rol = _fixture.Create<Rol>();

            // Act
            await _rolInteractor.CreateRol(rol);

            // Assert
            _mockRolRepository.Verify(x => x.CreateRol(It.IsAny<Rol>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public void GetRoles_Should_Return_All_Roles()
        {
            // Arrange
            var expectedRoles = _fixture.CreateMany<Rol>(5).ToList();
            
            _mockRolRepository
                .Setup(x => x.GetRoles())
                .Returns(expectedRoles);

            // Act
            var result = _rolInteractor.GetRoles();

            // Assert
            result.Should().BeEquivalentTo(expectedRoles);
            _mockRolRepository.Verify(x => x.GetRoles(), Times.Once);
        }

        [Fact]
        public void GetRolById_Should_Return_Role_When_Exists()
        {
            // Arrange
            var rolId = _fixture.Create<int>();
            var expectedRol = _fixture.Create<Rol>();
            
            _mockRolRepository
                .Setup(x => x.GetRolById(rolId))
                .Returns(expectedRol);

            // Act
            var result = _rolInteractor.GetRolById(rolId);

            // Assert
            result.Should().Be(expectedRol);
            _mockRolRepository.Verify(x => x.GetRolById(rolId), Times.Once);
        }

        [Fact]
        public void GetRolById_Should_Return_Null_When_Not_Exists()
        {
            // Arrange
            var rolId = _fixture.Create<int>();
            
            _mockRolRepository
                .Setup(x => x.GetRolById(rolId))
                .Returns((Rol?)null);

            // Act
            var result = _rolInteractor.GetRolById(rolId);

            // Assert
            result.Should().BeNull();
            _mockRolRepository.Verify(x => x.GetRolById(rolId), Times.Once);
        }

        [Fact]
        public async Task UpdateRol_Should_Update_Role_Successfully()
        {
            // Arrange
            var rol = _fixture.Create<Rol>();

            // Act
            await _rolInteractor.UpdateRol(rol);

            // Assert
            _mockRolRepository.Verify(x => x.UpdateRol(It.IsAny<Rol>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteRol_Should_Delete_Role_Successfully()
        {
            // Arrange
            var rolId = _fixture.Create<int>();

            // Act
            await _rolInteractor.DeleteRol(rolId);

            // Assert
            _mockRolRepository.Verify(x => x.DeleteRol(rolId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public void GetRolByClave_Should_Return_Role_When_Exists()
        {
            // Arrange
            var clave = "ADMIN_TENANT";
            var expectedRol = _fixture.Create<Rol>();
            
            _mockRolRepository
                .Setup(x => x.GetRolByClave(clave))
                .Returns(expectedRol);

            // Act
            var result = _rolInteractor.GetRolByClave(clave);

            // Assert
            result.Should().Be(expectedRol);
            _mockRolRepository.Verify(x => x.GetRolByClave(clave), Times.Once);
        }

        [Fact]
        public async Task AsignarPermiso_Should_Assign_Permission_Successfully()
        {
            // Arrange
            var rolId = _fixture.Create<int>();
            var permisoId = _fixture.Create<int>();

            // Act
            await _rolInteractor.AsignarPermiso(rolId, permisoId);

            // Assert
            _mockRolRepository.Verify(x => x.AsignarPermisoARol(rolId, permisoId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RemoverPermiso_Should_Remove_Permission_Successfully()
        {
            // Arrange
            var rolId = _fixture.Create<int>();
            var permisoId = _fixture.Create<int>();

            // Act
            await _rolInteractor.RemoverPermiso(rolId, permisoId);

            // Assert
            _mockRolRepository.Verify(x => x.RemoverPermisoDeRol(rolId, permisoId), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ObtenerPermisosRol_Should_Return_Role_Permissions()
        {
            // Arrange
            var rolId = _fixture.Create<int>();
            var expectedPermisos = _fixture.CreateMany<Permiso>(3).ToList();
            
            _mockRolRepository
                .Setup(x => x.ObtenerPermisosRol(rolId))
                .ReturnsAsync(expectedPermisos);

            // Act
            var result = await _rolInteractor.ObtenerPermisosRol(rolId);

            // Assert
            result.Should().BeEquivalentTo(expectedPermisos);
            _mockRolRepository.Verify(x => x.ObtenerPermisosRol(rolId), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetRolById_Should_Handle_Invalid_Id(int invalidId)
        {
            // Arrange
            _mockRolRepository
                .Setup(x => x.GetRolById(invalidId))
                .Returns((Rol?)null);

            // Act
            var result = _rolInteractor.GetRolById(invalidId);

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetRolByClave_Should_Handle_Invalid_Clave(string invalidClave)
        {
            // Arrange
            _mockRolRepository
                .Setup(x => x.GetRolByClave(invalidClave))
                .Returns((Rol?)null);

            // Act
            var result = _rolInteractor.GetRolByClave(invalidClave);

            // Assert
            result.Should().BeNull();
        }
    }
} 