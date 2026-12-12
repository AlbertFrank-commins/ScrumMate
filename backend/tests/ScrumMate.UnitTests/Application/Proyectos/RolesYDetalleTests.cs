using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Auth;
using ScrumMate.Application.Features.Kanban;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Proyectos;

public class RolesYDetalleTests
{
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IUsuarioActual> _usuarioActual = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _po = Guid.NewGuid();

    private Proyecto ProyectoConDev(Guid dev)
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, _po);
        proyecto.AgregarMiembro(dev, RolProyecto.Desarrollador);
        _proyectos.Setup(r => r.ObtenerConMiembrosAsync(proyecto.Id, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);
        return proyecto;
    }

    [Fact]
    public async Task CambiarRol_ElPoAscendeAUnDevAScrumMaster()
    {
        var dev = Guid.NewGuid();
        var proyecto = ProyectoConDev(dev);

        await new CambiarRolMiembroHandler(_proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CambiarRolMiembroCommand(proyecto.Id, dev, RolProyecto.ScrumMaster), CancellationToken.None);

        proyecto.ObtenerRol(dev).Should().Be(RolProyecto.ScrumMaster);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CambiarRol_ProyectoInexistente_LanzaNoEncontrado()
    {
        var accion = () => new CambiarRolMiembroHandler(_proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CambiarRolMiembroCommand(Guid.NewGuid(), Guid.NewGuid(), RolProyecto.ScrumMaster), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Fact]
    public async Task ObtenerProyecto_DevuelveLosMiembrosOrdenadosPorRol()
    {
        var dev = Guid.NewGuid();
        var proyecto = ProyectoConDev(dev);

        var detalle = await new ObtenerProyectoHandler(_proyectos.Object, _autorizacion.Object)
            .Handle(new ObtenerProyectoQuery(proyecto.Id), CancellationToken.None);

        detalle.Nombre.Should().Be("ScrumMate");
        detalle.Miembros.Select(m => m.Rol).Should().Equal(RolProyecto.ProductOwner, RolProyecto.Desarrollador);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(proyecto.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObtenerProyecto_Inexistente_LanzaNoEncontrado()
    {
        var accion = () => new ObtenerProyectoHandler(_proyectos.Object, _autorizacion.Object)
            .Handle(new ObtenerProyectoQuery(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Fact]
    public async Task MarcarCriterio_CualquierMiembroLoMarca()
    {
        var historia = Historia.Crear(Guid.NewGuid(), "Login", null, Prioridad.Media, null, 1);
        var criterio = historia.AgregarCriterio("dado", "cuando", "entonces");
        _historias.Setup(r => r.ObtenerCriterioPorIdAsync(criterio.Id, It.IsAny<CancellationToken>())).ReturnsAsync(criterio);
        _historias.Setup(r => r.ObtenerConCriteriosAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);

        var dto = await new MarcarCriterioHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new MarcarCriterioCommand(criterio.Id, true), CancellationToken.None);

        dto.Cumplido.Should().BeTrue();
        _autorizacion.Verify(a => a.ExigirMiembroAsync(historia.ProyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarcarCriterio_Inexistente_LanzaNoEncontrado()
    {
        var accion = () => new MarcarCriterioHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new MarcarCriterioCommand(Guid.NewGuid(), true), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Fact]
    public async Task UsuarioActual_Borrado_LanzaNoEncontrado()
    {
        _usuarioActual.Setup(u => u.Id).Returns(Guid.NewGuid());

        var accion = () => new ObtenerUsuarioActualHandler(_usuarioActual.Object, _usuarios.Object)
            .Handle(new ObtenerUsuarioActualQuery(), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }
}
