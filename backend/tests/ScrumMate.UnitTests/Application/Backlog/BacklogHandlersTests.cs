using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Backlog;

public class BacklogHandlersTests
{
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IEpicaRepository> _epicas = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    [Fact]
    public async Task CrearHistoria_LaPoneAlFinalDelBacklog()
    {
        _historias.Setup(r => r.SiguienteOrdenAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(4);

        var historia = await new CrearHistoriaHandler(_historias.Object, _epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CrearHistoriaCommand(_proyectoId, "Nueva historia", null, Prioridad.Media, null), CancellationToken.None);

        historia.OrdenBacklog.Should().Be(4);
        _historias.Verify(r => r.AgregarAsync(It.IsAny<Historia>(), It.IsAny<CancellationToken>()), Times.Once);
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ProductOwner), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CrearHistoria_EpicaDeOtroProyecto_LanzaNoEncontrado()
    {
        var epicaAjena = Epica.Crear(Guid.NewGuid(), "Otra", null, null);
        _epicas.Setup(r => r.ObtenerPorIdAsync(epicaAjena.Id, It.IsAny<CancellationToken>())).ReturnsAsync(epicaAjena);

        var accion = () => new CrearHistoriaHandler(_historias.Object, _epicas.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CrearHistoriaCommand(_proyectoId, "Historia", null, Prioridad.Media, epicaAjena.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Reordenar_AsignaElOrdenSegunLaLista()
    {
        var a = Historia.Crear(_proyectoId, "A", null, Prioridad.Media, null, 1);
        var b = Historia.Crear(_proyectoId, "B", null, Prioridad.Media, null, 2);
        var c = Historia.Crear(_proyectoId, "C", null, Prioridad.Media, null, 3);
        _historias.Setup(r => r.ListarBacklogAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Historia> { a, b, c });

        await new ReordenarBacklogHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ReordenarBacklogCommand(_proyectoId, [c.Id, a.Id, b.Id]), CancellationToken.None);

        c.OrdenBacklog.Should().Be(1);
        a.OrdenBacklog.Should().Be(2);
        b.OrdenBacklog.Should().Be(3);
    }

    [Fact]
    public async Task Reordenar_ListaIncompleta_LanzaConflicto()
    {
        var a = Historia.Crear(_proyectoId, "A", null, Prioridad.Media, null, 1);
        var b = Historia.Crear(_proyectoId, "B", null, Prioridad.Media, null, 2);
        _historias.Setup(r => r.ListarBacklogAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Historia> { a, b });

        var accion = () => new ReordenarBacklogHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ReordenarBacklogCommand(_proyectoId, [b.Id]), CancellationToken.None);

        await accion.Should().ThrowAsync<ConflictoException>();
        a.OrdenBacklog.Should().Be(1);
    }

    [Fact]
    public async Task Estimar_CualquierMiembroPuede()
    {
        var historia = Historia.Crear(_proyectoId, "A", null, Prioridad.Media, null, 1);
        _historias.Setup(r => r.ObtenerPorIdAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);

        var dto = await new EstimarHistoriaHandler(_historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new EstimarHistoriaCommand(historia.Id, 8), CancellationToken.None);

        dto.Puntos.Should().Be(8);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
        _autorizacion.Verify(a => a.ExigirRolAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<RolProyecto>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Obtener_HistoriaInexistente_LanzaNoEncontrado()
    {
        var accion = () => new ObtenerHistoriaHandler(_historias.Object, _autorizacion.Object)
            .Handle(new ObtenerHistoriaQuery(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }
}
