using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Ia;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Ia;

/// <summary>Los handlers de IA comprueban permisos y delegan en el asistente; no guardan nada (RN-10).</summary>
public class IaHandlersTests
{
    private readonly Mock<IAsistenteIaService> _asistente = new();
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<ISugerenciaIaRepository> _sugerencias = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private Historia NuevaHistoria()
    {
        var historia = Historia.Crear(_proyectoId, "Login", null, Prioridad.Media, null, 1);
        _historias.Setup(r => r.ObtenerConCriteriosAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        return historia;
    }

    private void VerificarSoloProductOwner() =>
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ProductOwner), It.IsAny<CancellationToken>()), Times.Once);

    [Fact]
    public async Task GenerarHistorias_SoloElPo_YDevuelveLaSugerencia()
    {
        var proyecto = Proyecto.Crear("Demo", null, Guid.NewGuid());
        _proyectos.Setup(r => r.ObtenerPorIdAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);
        var esperada = new SugerenciaHistoriasDto(Guid.NewGuid(), [new HistoriaSugeridaDto("T", "PO", "algo", "valor", Prioridad.Alta)]);
        _asistente.Setup(a => a.GenerarHistoriasAsync(proyecto, "una idea larga", It.IsAny<CancellationToken>())).ReturnsAsync(esperada);

        var dto = await new GenerarHistoriasHandler(_asistente.Object, _proyectos.Object, _autorizacion.Object)
            .Handle(new GenerarHistoriasCommand(_proyectoId, "una idea larga"), CancellationToken.None);

        dto.Should().BeSameAs(esperada);
        VerificarSoloProductOwner();
    }

    [Fact]
    public async Task GenerarHistorias_ProyectoInexistente_NoLlamaAlModelo()
    {
        var accion = () => new GenerarHistoriasHandler(_asistente.Object, _proyectos.Object, _autorizacion.Object)
            .Handle(new GenerarHistoriasCommand(_proyectoId, "una idea larga"), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
        _asistente.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerarCriterios_SoloElPo()
    {
        var historia = NuevaHistoria();
        var esperada = new SugerenciaCriteriosDto(Guid.NewGuid(), [new CriterioSugeridoDto("d", "c", "e")]);
        _asistente.Setup(a => a.GenerarCriteriosAsync(historia, It.IsAny<CancellationToken>())).ReturnsAsync(esperada);

        var dto = await new GenerarCriteriosHandler(_asistente.Object, _historias.Object, _autorizacion.Object)
            .Handle(new GenerarCriteriosCommand(historia.Id), CancellationToken.None);

        dto.Should().BeSameAs(esperada);
        VerificarSoloProductOwner();
    }

    [Fact]
    public async Task SugerirEstimacion_CualquierMiembro()
    {
        var historia = NuevaHistoria();
        _asistente.Setup(a => a.SugerirEstimacionAsync(historia, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EstimacionSugeridaDto(Guid.NewGuid(), 5, "Mediana"));

        var dto = await new SugerirEstimacionHandler(_asistente.Object, _historias.Object, _autorizacion.Object)
            .Handle(new SugerirEstimacionCommand(historia.Id), CancellationToken.None);

        dto.Puntos.Should().Be(5);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResumirSprint_CualquierMiembro()
    {
        var sprint = Sprint.Crear(_proyectoId, "Sprint", null, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        _sprints.Setup(r => r.ObtenerPorIdAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        _asistente.Setup(a => a.ResumirSprintAsync(sprint, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResumenSprintDto(Guid.NewGuid(), "Bien", [], [], "Seguir"));

        var dto = await new ResumirSprintHandler(_asistente.Object, _sprints.Object, _autorizacion.Object)
            .Handle(new ResumirSprintCommand(sprint.Id), CancellationToken.None);

        dto.Avance.Should().Be("Bien");
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResumirSprint_Inexistente_LanzaNoEncontrado()
    {
        var accion = () => new ResumirSprintHandler(_asistente.Object, _sprints.Object, _autorizacion.Object)
            .Handle(new ResumirSprintCommand(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    private SugerenciaIa Sugerencia()
    {
        var sugerencia = SugerenciaIa.Crear(_proyectoId, Guid.NewGuid(), TipoSugerencia.Historias, null, "idea", "{}", "qwen2.5:3b", 100);
        _sugerencias.Setup(r => r.ObtenerPorIdAsync(sugerencia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sugerencia);
        return sugerencia;
    }

    [Fact]
    public async Task Rechazar_MarcaLaSugerenciaYGuarda()
    {
        var sugerencia = Sugerencia();

        await new RechazarSugerenciaHandler(_sugerencias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new RechazarSugerenciaCommand(sugerencia.Id), CancellationToken.None);

        sugerencia.Aceptada.Should().BeFalse();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Rechazar_DosVeces_LanzaRN10()
    {
        var sugerencia = Sugerencia();
        sugerencia.Rechazar();

        var accion = () => new RechazarSugerenciaHandler(_sugerencias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new RechazarSugerenciaCommand(sugerencia.Id), CancellationToken.None);

        await accion.Should().ThrowAsync<ReglaNegocioException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Rechazar_Inexistente_LanzaNoEncontrado()
    {
        var accion = () => new RechazarSugerenciaHandler(_sugerencias.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new RechazarSugerenciaCommand(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EstadoIa_ReflejaLoQueDiceElProveedor(bool disponible)
    {
        var llm = new Mock<ILlmProvider>();
        llm.Setup(l => l.ComprobarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new EstadoLlm(disponible, "qwen2.5:3b", "mensaje"));

        var estado = await new ObtenerEstadoIaHandler(llm.Object).Handle(new ObtenerEstadoIaQuery(), CancellationToken.None);

        estado.Should().Be(new EstadoIaDto(disponible, "qwen2.5:3b", "mensaje"));
    }
}
