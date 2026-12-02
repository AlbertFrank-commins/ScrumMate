using Moq;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Kanban;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Kanban;

public class KanbanHandlersTests
{
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IUsuarioActual> _usuarioActual = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();
    private readonly Guid _usuarioId = Guid.NewGuid();

    public KanbanHandlersTests()
    {
        _usuarioActual.Setup(u => u.Id).Returns(_usuarioId);
    }

    private Sprint NuevoSprint(bool activo)
    {
        var sprint = Sprint.Crear(_proyectoId, "Sprint", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        if (activo)
        {
            sprint.Iniciar(false);
        }

        _sprints.Setup(r => r.ObtenerPorIdAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        return sprint;
    }

    private Historia HistoriaEn(Sprint sprint, int puntos = 3, int orden = 1)
    {
        var historia = Historia.Crear(_proyectoId, $"Historia {orden}", null, Prioridad.Media, null, orden);
        historia.Estimar(puntos);
        sprint.AgregarHistoria(historia);
        _historias.Setup(r => r.ObtenerConCriteriosAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        _historias.Setup(r => r.ObtenerPorIdAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        return historia;
    }

    private CambiarEstadoHistoriaHandler CambiarEstado() =>
        new(_historias.Object, _sprints.Object, _usuarioActual.Object, _autorizacion.Object, _unitOfWork.Object);

    [Fact]
    public async Task CambiarEstado_SprintActivo_MueveYRegistraAlUsuario()
    {
        var historia = HistoriaEn(NuevoSprint(activo: true));

        var dto = await CambiarEstado().Handle(new CambiarEstadoHistoriaCommand(historia.Id, EstadoHistoria.EnProgreso), CancellationToken.None);

        dto.Estado.Should().Be(EstadoHistoria.EnProgreso);
        historia.Historial.Should().ContainSingle().Which.UsuarioId.Should().Be(_usuarioId);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CambiarEstado_SprintPlanificado_Lanza()
    {
        var historia = HistoriaEn(NuevoSprint(activo: false));

        var accion = () => CambiarEstado().Handle(new CambiarEstadoHistoriaCommand(historia.Id, EstadoHistoria.EnProgreso), CancellationToken.None);

        (await accion.Should().ThrowAsync<ReglaNegocioException>()).Which.Codigo.Should().Be("SPRINT-NO-ACTIVO");
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Asignar_UsuarioQueNoEsMiembro_Lanza()
    {
        var historia = HistoriaEn(NuevoSprint(activo: true));
        var proyecto = Proyecto.Crear("ScrumMate", null, _usuarioId);
        _proyectos.Setup(r => r.ObtenerConMiembrosAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);

        var accion = () => new AsignarHistoriaHandler(_historias.Object, _proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AsignarHistoriaCommand(historia.Id, Guid.NewGuid()), CancellationToken.None);

        (await accion.Should().ThrowAsync<ReglaNegocioException>()).Which.Codigo.Should().Be("ASIGNADO-NO-MIEMBRO");
        historia.AsignadoAId.Should().BeNull();
    }

    [Fact]
    public async Task Asignar_Miembro_LoAsigna()
    {
        var historia = HistoriaEn(NuevoSprint(activo: true));
        var proyecto = Proyecto.Crear("ScrumMate", null, _usuarioId);
        _proyectos.Setup(r => r.ObtenerConMiembrosAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);

        var dto = await new AsignarHistoriaHandler(_historias.Object, _proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AsignarHistoriaCommand(historia.Id, _usuarioId), CancellationToken.None);

        dto.AsignadoAId.Should().Be(_usuarioId);
    }

    [Fact]
    public async Task Tablero_SiempreCuatroColumnasConPuntos()
    {
        var sprint = NuevoSprint(activo: true);
        var a = HistoriaEn(sprint, 5, 1);
        var b = HistoriaEn(sprint, 3, 2);
        var c = HistoriaEn(sprint, 2, 3);
        a.CambiarEstado(EstadoHistoria.EnProgreso, _usuarioId);
        _historias.Setup(r => r.ListarPorSprintAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Historia> { a, b, c });

        var tablero = await new ObtenerTableroHandler(_sprints.Object, _historias.Object, _autorizacion.Object)
            .Handle(new ObtenerTableroQuery(sprint.Id), CancellationToken.None);

        tablero.Columnas.Select(x => x.Estado).Should().Equal(
            EstadoHistoria.PorHacer, EstadoHistoria.EnProgreso, EstadoHistoria.EnRevision, EstadoHistoria.Hecho);
        tablero.Columnas[0].Puntos.Should().Be(5);
        tablero.Columnas[0].Historias.Select(h => h.Id).Should().Equal(b.Id, c.Id);
        tablero.Columnas[1].Puntos.Should().Be(5);
        tablero.Columnas[2].Historias.Should().BeEmpty();
    }
}
