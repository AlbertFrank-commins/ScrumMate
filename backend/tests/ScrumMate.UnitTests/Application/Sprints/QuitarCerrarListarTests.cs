using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Sprints;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Sprints;

public class QuitarCerrarListarTests
{
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private (Sprint Sprint, Historia Historia) SprintConUnaHistoria()
    {
        var sprint = Sprint.Crear(_proyectoId, "Sprint", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        var historia = Historia.Crear(_proyectoId, "Login", null, Prioridad.Media, null, 1);
        historia.Estimar(5);
        sprint.AgregarHistoria(historia);
        _sprints.Setup(r => r.ObtenerConHistoriasAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        _historias.Setup(r => r.ObtenerPorIdAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        return (sprint, historia);
    }

    [Fact]
    public async Task QuitarHistoria_VuelveAlBacklog()
    {
        var (sprint, historia) = SprintConUnaHistoria();

        await new QuitarHistoriaDeSprintHandler(_sprints.Object, _historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new QuitarHistoriaDeSprintCommand(sprint.Id, historia.Id), CancellationToken.None);

        historia.SprintId.Should().BeNull();
        sprint.Historias.Should().BeEmpty();
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ScrumMaster), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task QuitarHistoria_SprintInexistente_LanzaNoEncontrado()
    {
        var accion = () => new QuitarHistoriaDeSprintHandler(_sprints.Object, _historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new QuitarHistoriaDeSprintCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Fact]
    public async Task Cerrar_SprintActivo_LoCierraYGuarda()
    {
        var (sprint, historia) = SprintConUnaHistoria();
        sprint.Iniciar(existeOtroSprintActivo: false);

        await new CerrarSprintHandler(_sprints.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CerrarSprintCommand(sprint.Id), CancellationToken.None);

        sprint.Estado.Should().Be(EstadoSprint.Cerrado);
        sprint.PuntosComprometidosAlCierre.Should().Be(5);
        historia.SprintId.Should().BeNull("no estaba terminada");
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Cerrar_SprintPlanificado_LanzaReglaDeNegocio()
    {
        var (sprint, _) = SprintConUnaHistoria();

        var accion = () => new CerrarSprintHandler(_sprints.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CerrarSprintCommand(sprint.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<ReglaNegocioException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Listar_DevuelveLosSprintsDelProyecto()
    {
        var uno = Sprint.Crear(_proyectoId, "Sprint 1", null, new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 15));
        var dos = Sprint.Crear(_proyectoId, "Sprint 2", "Meta", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 29));
        _sprints.Setup(r => r.ListarPorProyectoAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync([uno, dos]);

        var lista = await new ListarSprintsHandler(_sprints.Object, _autorizacion.Object).Handle(new ListarSprintsQuery(_proyectoId), CancellationToken.None);

        lista.Select(s => s.Nombre).Should().Equal("Sprint 1", "Sprint 2");
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
