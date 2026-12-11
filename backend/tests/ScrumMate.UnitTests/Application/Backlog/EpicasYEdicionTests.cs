using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Backlog;

public class EpicasYEdicionTests
{
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IEpicaRepository> _epicas = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private Historia NuevaHistoria(bool conCriterios = false)
    {
        var historia = Historia.Crear(_proyectoId, "Login", null, Prioridad.Media, null, 1);
        _historias.Setup(r => r.ObtenerPorIdAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        _historias.Setup(r => r.ObtenerConCriteriosAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        return historia;
    }

    private void VerificarSoloProductOwner() =>
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ProductOwner), It.IsAny<CancellationToken>()), Times.Once);

    [Fact]
    public async Task CrearEpica_UsaColorPorDefectoYGuarda()
    {
        var epica = await new CrearEpicaHandler(_epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CrearEpicaCommand(_proyectoId, "Pagos", null, null), CancellationToken.None);

        epica.Titulo.Should().Be("Pagos");
        epica.Color.Should().NotBeNullOrEmpty();
        _epicas.Verify(r => r.AgregarAsync(It.Is<Epica>(e => e.Id == epica.Id), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
        VerificarSoloProductOwner();
    }

    [Fact]
    public async Task ListarEpicas_ExigeSerMiembro()
    {
        _epicas.Setup(r => r.ListarPorProyectoAsync(_proyectoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([Epica.Crear(_proyectoId, "A", null, null), Epica.Crear(_proyectoId, "B", null, "#000000")]);

        var epicas = await new ListarEpicasHandler(_epicas.Object, _autorizacion.Object).Handle(new ListarEpicasQuery(_proyectoId), CancellationToken.None);

        epicas.Select(e => e.Titulo).Should().Equal("A", "B");
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObtenerBacklog_DevuelveLasHistoriasEnOrden()
    {
        var a = Historia.Crear(_proyectoId, "A", null, Prioridad.Alta, null, 1);
        var b = Historia.Crear(_proyectoId, "B", null, Prioridad.Baja, null, 2);
        _historias.Setup(r => r.ListarBacklogAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync([a, b]);

        var backlog = await new ObtenerBacklogHandler(_historias.Object, _autorizacion.Object).Handle(new ObtenerBacklogQuery(_proyectoId), CancellationToken.None);

        backlog.Select(h => h.Titulo).Should().Equal("A", "B");
    }

    [Fact]
    public async Task ActualizarHistoria_CambiaLosDatos()
    {
        var historia = NuevaHistoria();
        var epica = Epica.Crear(_proyectoId, "Auth", null, null);
        _epicas.Setup(r => r.ObtenerPorIdAsync(epica.Id, It.IsAny<CancellationToken>())).ReturnsAsync(epica);

        var dto = await new ActualizarHistoriaHandler(_historias.Object, _epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ActualizarHistoriaCommand(historia.Id, "Login con correo", "Detalle", Prioridad.Alta, epica.Id), CancellationToken.None);

        dto.Titulo.Should().Be("Login con correo");
        dto.Prioridad.Should().Be(Prioridad.Alta);
        dto.EpicaId.Should().Be(epica.Id);
        VerificarSoloProductOwner();
    }

    [Fact]
    public async Task ActualizarHistoria_Inexistente_LanzaNoEncontrado()
    {
        var accion = () => new ActualizarHistoriaHandler(_historias.Object, _epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ActualizarHistoriaCommand(Guid.NewGuid(), "X", null, Prioridad.Media, null), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Fact]
    public async Task ActualizarHistoria_EpicaInexistente_NoGuarda()
    {
        var historia = NuevaHistoria();

        var accion = () => new ActualizarHistoriaHandler(_historias.Object, _epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ActualizarHistoriaCommand(historia.Id, "X", null, Prioridad.Media, Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
        historia.Titulo.Should().Be("Login");
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AgregarCriterio_LoAñadeALaHistoria()
    {
        var historia = NuevaHistoria(conCriterios: true);

        var criterio = await new AgregarCriterioHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AgregarCriterioCommand(historia.Id, "dado", "cuando", "entonces"), CancellationToken.None);

        criterio.Cumplido.Should().BeFalse();
        historia.Criterios.Should().ContainSingle(c => c.Id == criterio.Id);
        VerificarSoloProductOwner();
    }

    [Fact]
    public async Task EliminarHistoria_DelBacklog_LaElimina()
    {
        var historia = NuevaHistoria();

        await new EliminarHistoriaHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new EliminarHistoriaCommand(historia.Id), CancellationToken.None);

        _historias.Verify(r => r.Eliminar(historia), Times.Once);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EliminarHistoria_EnUnSprint_LanzaConflicto()
    {
        var historia = NuevaHistoria();
        historia.Estimar(3);
        historia.MoverASprint(Guid.NewGuid());

        var accion = () => new EliminarHistoriaHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new EliminarHistoriaCommand(historia.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<ConflictoException>();
        _historias.Verify(r => r.Eliminar(It.IsAny<Historia>()), Times.Never);
    }
}
