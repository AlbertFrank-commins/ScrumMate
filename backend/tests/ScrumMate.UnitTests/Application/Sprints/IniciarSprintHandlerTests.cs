using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Sprints;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Sprints;

public class IniciarSprintHandlerTests
{
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private Sprint NuevoSprint()
    {
        var sprint = Sprint.Crear(_proyectoId, "Sprint", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        _sprints.Setup(r => r.ObtenerPorIdAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        return sprint;
    }

    private IniciarSprintHandler Handler() => new(_sprints.Object, _autorizacion.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_UsuarioNoScrumMaster_LanzaProhibido()
    {
        var sprint = NuevoSprint();
        _autorizacion.Setup(a => a.ExigirRolAsync(_proyectoId, It.IsAny<IReadOnlyCollection<RolProyecto>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ProhibidoException("Solo el Scrum Master."));

        var accion = () => Handler().Handle(new IniciarSprintCommand(sprint.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<ProhibidoException>();
        sprint.Estado.Should().Be(EstadoSprint.Planificado);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_SinOtroActivo_LoIniciaYGuarda()
    {
        var sprint = NuevoSprint();

        await Handler().Handle(new IniciarSprintCommand(sprint.Id), CancellationToken.None);

        sprint.Estado.Should().Be(EstadoSprint.Activo);
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ScrumMaster), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ConOtroActivo_LanzaRN01()
    {
        var activo = Sprint.Crear(_proyectoId, "Activo", null, new DateOnly(2026, 11, 23), new DateOnly(2026, 12, 6));
        activo.Iniciar(false);
        _sprints.Setup(r => r.ObtenerActivoAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(activo);
        var sprint = NuevoSprint();

        var accion = () => Handler().Handle(new IniciarSprintCommand(sprint.Id), CancellationToken.None);

        (await accion.Should().ThrowAsync<ReglaNegocioException>()).Which.Codigo.Should().Be(ReglasNegocio.UnSprintActivo);
    }

    [Fact]
    public async Task Handle_SprintNoExiste_LanzaNoEncontrado()
    {
        var accion = () => Handler().Handle(new IniciarSprintCommand(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }
}
