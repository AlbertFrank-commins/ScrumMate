using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Sprints;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Sprints;

public class SprintsHandlersTests
{
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private Sprint SprintConHistorias()
    {
        var sprint = Sprint.Crear(_proyectoId, "Sprint", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        _sprints.Setup(r => r.ObtenerConHistoriasAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        return sprint;
    }

    [Fact]
    public async Task CrearSprint_ExigeScrumMasterYGuarda()
    {
        var id = await new CrearSprintHandler(_sprints.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new CrearSprintCommand(_proyectoId, "Sprint 1", "Meta", new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20)), CancellationToken.None);

        id.Should().NotBeEmpty();
        _sprints.Verify(r => r.AgregarAsync(It.Is<Sprint>(s => s.Id == id), It.IsAny<CancellationToken>()), Times.Once);
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ScrumMaster), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AgregarHistoria_DeOtroProyecto_LanzaNoEncontrado()
    {
        var sprint = SprintConHistorias();
        var ajena = Historia.Crear(Guid.NewGuid(), "Ajena", null, Prioridad.Media, null, 1);
        ajena.Estimar(3);
        _historias.Setup(r => r.ObtenerPorIdAsync(ajena.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ajena);

        var accion = () => new AgregarHistoriaASprintHandler(_sprints.Object, _historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AgregarHistoriaASprintCommand(sprint.Id, ajena.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
        ajena.SprintId.Should().BeNull();
    }

    [Fact]
    public async Task AgregarHistoria_Estimada_LaMeteEnElSprint()
    {
        var sprint = SprintConHistorias();
        var historia = Historia.Crear(_proyectoId, "Login", null, Prioridad.Alta, null, 1);
        historia.Estimar(5);
        _historias.Setup(r => r.ObtenerPorIdAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);

        await new AgregarHistoriaASprintHandler(_sprints.Object, _historias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new AgregarHistoriaASprintCommand(sprint.Id, historia.Id), CancellationToken.None);

        historia.SprintId.Should().Be(sprint.Id);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ObtenerSprint_DevuelvePuntos()
    {
        var sprint = SprintConHistorias();
        var historia = Historia.Crear(_proyectoId, "Login", null, Prioridad.Alta, null, 1);
        historia.Estimar(8);
        sprint.AgregarHistoria(historia);

        var dto = await new ObtenerSprintHandler(_sprints.Object, _autorizacion.Object)
            .Handle(new ObtenerSprintQuery(sprint.Id), CancellationToken.None);

        dto.PuntosComprometidos.Should().Be(8);
        dto.PuntosCompletados.Should().Be(0);
        dto.Estado.Should().Be(EstadoSprint.Planificado);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CrearSprint_Validador_ExigeNombre()
    {
        var resultado = new CrearSprintValidator().Validate(
            new CrearSprintCommand(_proyectoId, "", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20)));

        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.PropertyName == nameof(CrearSprintCommand.Nombre));
    }
}
