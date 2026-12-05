using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Proyectos;

public class MiembrosHandlersTests
{
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUsuarioActual> _usuarioActual = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _albert = Guid.NewGuid();
    private readonly Proyecto _proyecto;

    public MiembrosHandlersTests()
    {
        _usuarioActual.Setup(u => u.Id).Returns(_albert);
        _proyecto = Proyecto.Crear("ScrumMate", null, _albert);
        _proyectos.Setup(r => r.ObtenerConMiembrosAsync(_proyecto.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_proyecto);
    }

    [Fact]
    public async Task Agregar_CorreoRegistrado_AgregaConElRolPedido()
    {
        var eliana = Usuario.Crear("Eliana", "eliana@scrummate.dev", "hash");
        _usuarios.Setup(r => r.ObtenerPorEmailAsync("eliana@scrummate.dev", It.IsAny<CancellationToken>())).ReturnsAsync(eliana);

        var miembro = await new AgregarMiembroHandler(_proyectos.Object, _usuarios.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AgregarMiembroCommand(_proyecto.Id, " Eliana@ScrumMate.dev ", RolProyecto.Desarrollador), CancellationToken.None);

        miembro.Nombre.Should().Be("Eliana");
        _proyecto.ObtenerRol(eliana.Id).Should().Be(RolProyecto.Desarrollador);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Agregar_CorreoSinCuenta_LanzaNoEncontrado()
    {
        var accion = () => new AgregarMiembroHandler(_proyectos.Object, _usuarios.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AgregarMiembroCommand(_proyecto.Id, "nadie@scrummate.dev", RolProyecto.Desarrollador), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Quitar_ElMismoUsuario_SoloExigeSerMiembro()
    {
        var ezequiel = Guid.NewGuid();
        _proyecto.AgregarMiembro(ezequiel, RolProyecto.Desarrollador);
        _usuarioActual.Setup(u => u.Id).Returns(ezequiel);

        await new QuitarMiembroHandler(_proyectos.Object, _autorizacion.Object, _usuarioActual.Object, _unitOfWork.Object)
            .Handle(new QuitarMiembroCommand(_proyecto.Id, ezequiel), CancellationToken.None);

        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyecto.Id, It.IsAny<CancellationToken>()), Times.Once);
        _autorizacion.Verify(a => a.ExigirRolAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<RolProyecto>>(), It.IsAny<CancellationToken>()), Times.Never);
        _proyecto.ObtenerRol(ezequiel).Should().BeNull();
    }

    [Fact]
    public async Task Quitar_OtroUsuario_ExigeProductOwner()
    {
        var ezequiel = Guid.NewGuid();
        _proyecto.AgregarMiembro(ezequiel, RolProyecto.Desarrollador);

        await new QuitarMiembroHandler(_proyectos.Object, _autorizacion.Object, _usuarioActual.Object, _unitOfWork.Object)
            .Handle(new QuitarMiembroCommand(_proyecto.Id, ezequiel), CancellationToken.None);

        _autorizacion.Verify(a => a.ExigirRolAsync(_proyecto.Id,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Contains(RolProyecto.ProductOwner)), It.IsAny<CancellationToken>()), Times.Once);
    }
}
