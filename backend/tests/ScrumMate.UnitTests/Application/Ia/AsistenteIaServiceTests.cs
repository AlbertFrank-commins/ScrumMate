using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.IA;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;
using ScrumMate.Infrastructure.IA;

namespace ScrumMate.UnitTests.Application.Ia;

public class AsistenteIaServiceTests
{
    private const string HistoriaJson = "{ \"titulo\": \"Iniciar sesión\", \"comoUn\": \"usuario\", \"quiero\": \"entrar con mi correo\", \"para\": \"ver mis proyectos\", \"prioridad\": \"Alta\" }";

    private readonly Mock<ISugerenciaIaRepository> _sugerencias = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IHistorialEstadoRepository> _historial = new();
    private readonly Mock<IUsuarioActual> _usuario = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly List<SugerenciaIa> _guardadas = [];
    private readonly Proyecto _proyecto = Proyecto.Crear("ScrumMate", "Gestor ágil con IA local", Guid.NewGuid());

    public AsistenteIaServiceTests()
    {
        _usuario.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sugerencias.Setup(r => r.AgregarAsync(It.IsAny<SugerenciaIa>(), It.IsAny<CancellationToken>()))
            .Callback<SugerenciaIa, CancellationToken>((s, _) => _guardadas.Add(s));
        _historias.Setup(r => r.ContarPorEstadoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<EstadoHistoria, int> { [EstadoHistoria.PorHacer] = 2 });
        _historias.Setup(r => r.ListarBacklogAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _historias.Setup(r => r.ListarPorSprintAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _historial.Setup(r => r.ListarPorSprintAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
    }

    private AsistenteIaService Servicio(LlmGuionado llm) => new(
        llm,
        new FilePromptRepository(Options.Create(new OllamaOptions { RutaPrompts = "prompts" })),
        new LlmRespuestaValidator(),
        _sugerencias.Object,
        _historias.Object,
        _sprints.Object,
        _historial.Object,
        _usuario.Object,
        _unitOfWork.Object,
        TimeProvider.System,
        NullLogger<AsistenteIaService>.Instance);

    [Fact]
    public async Task GenerarHistorias_GuardaLaSugerenciaPendienteYNoCreaHistorias()
    {
        var llm = new LlmGuionado($"{{ \"historias\": [ {HistoriaJson} ] }}");

        var dto = await Servicio(llm).GenerarHistoriasAsync(_proyecto, "Quiero que los usuarios inicien sesión");

        dto.Historias.Should().ContainSingle().Which.Prioridad.Should().Be(Prioridad.Alta);
        var guardada = _guardadas.Should().ContainSingle().Subject;
        guardada.Id.Should().Be(dto.SugerenciaId);
        guardada.Tipo.Should().Be(TipoSugerencia.Historias);
        guardada.Aceptada.Should().BeNull();
        guardada.Modelo.Should().Be("modelo-prueba");
        guardada.SalidaJson.Should().Contain("\"prioridad\":\"Alta\"");
        _historias.Verify(r => r.AgregarAsync(It.IsAny<Historia>(), It.IsAny<CancellationToken>()), Times.Never);

        var prompt = llm.Peticiones.Single().Mensajes.Single().Contenido;
        prompt.Should().Contain("ScrumMate (Gestor ágil con IA local)").And.Contain("inicien sesión").And.NotContain("{{");
        llm.Peticiones.Single().FormatoJson.Should().BeTrue();
    }

    [Fact]
    public async Task GenerarHistorias_RespuestaInvalida_ReintentaExplicandoElError()
    {
        var llm = new LlmGuionado("{ \"historias\": [] }", $"{{ \"historias\": [ {HistoriaJson} ] }}");

        var dto = await Servicio(llm).GenerarHistoriasAsync(_proyecto, "Quiero que los usuarios inicien sesión");

        dto.Historias.Should().HaveCount(1);
        llm.Peticiones.Should().HaveCount(2);
        var correccion = llm.Peticiones[1].Mensajes;
        correccion.Should().HaveCount(3);
        correccion[1].Rol.Should().Be("assistant");
        correccion[2].Contenido.Should().Contain("está vacía");
    }

    [Fact]
    public async Task GenerarHistorias_DosRespuestasInvalidas_LanzaYNoGuardaNada()
    {
        var llm = new LlmGuionado("no sé", "{ \"historias\": [ { \"titulo\": \"\" } ] }");

        var accion = () => Servicio(llm).GenerarHistoriasAsync(_proyecto, "Quiero que los usuarios inicien sesión");

        await accion.Should().ThrowAsync<RespuestaIaInvalidaException>();
        _guardadas.Should().BeEmpty();
    }

    [Fact]
    public async Task GenerarHistorias_MasDeSeis_SeQuedaConSeis()
    {
        var muchas = string.Join(",", Enumerable.Repeat(HistoriaJson, 9));
        var llm = new LlmGuionado($"{{ \"historias\": [ {muchas} ] }}");

        var dto = await Servicio(llm).GenerarHistoriasAsync(_proyecto, "Quiero que los usuarios inicien sesión");

        dto.Historias.Should().HaveCount(RespuestasIa.MaximoHistorias);
    }

    [Fact]
    public async Task SugerirEstimacion_PuntosNoFibonacci_ReintentaYUsaElSegundo()
    {
        var historia = Historia.Crear(_proyecto.Id, "Login", "Entrar con correo", Prioridad.Alta, null, 1);
        historia.AgregarCriterio("credenciales válidas", "entro", "veo mis proyectos");
        var llm = new LlmGuionado("{ \"puntos\": 4, \"justificacion\": \"medio\" }", "{ \"puntos\": 5, \"justificacion\": \"Formulario y validación.\" }");

        var dto = await Servicio(llm).SugerirEstimacionAsync(historia);

        dto.Puntos.Should().Be(5);
        historia.Puntos.Should().BeNull();
        _guardadas.Single().ObjetivoId.Should().Be(historia.Id);
        llm.Peticiones[0].Mensajes[0].Contenido.Should().Contain("Dado credenciales válidas");
        llm.Peticiones[1].Mensajes[2].Contenido.Should().Contain("debe ser uno de 1, 2, 3, 5, 8, 13, 21");
    }

    [Fact]
    public async Task ResumirSprint_IncluyeLasHistoriasYGuardaUnResumenInformativo()
    {
        var sprint = Sprint.Crear(_proyecto.Id, "Sprint 1", "Login listo", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14));
        var historia = Historia.Crear(_proyecto.Id, "Login", null, Prioridad.Alta, null, 1);
        historia.Estimar(5);
        _historias.Setup(r => r.ListarPorSprintAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync([historia]);
        var llm = new LlmGuionado("{ \"avance\": \"Va bien\", \"bloqueos\": [], \"riesgos\": [\"Poco tiempo\"], \"recomendacion\": \"Priorizar login\" }");

        var dto = await Servicio(llm).ResumirSprintAsync(sprint);

        dto.Riesgos.Should().Equal("Poco tiempo");
        llm.Peticiones[0].Mensajes[0].Contenido.Should().Contain("Login listo").And.Contain("- Login | PorHacer | 5 pts");
        _guardadas.Single().Tipo.Should().Be(TipoSugerencia.ResumenSprint);
    }

    [Fact]
    public async Task Chat_EmiteLosFragmentosYGuardaLaConversacionAlTerminar()
    {
        var llm = new LlmGuionado("El sprint |va bien.");

        var partes = new List<string>();
        await foreach (var parte in Servicio(llm).ChatAsync(_proyecto, "¿Cómo va el sprint?"))
        {
            partes.Add(parte);
        }

        partes.Should().Equal("El sprint ", "va bien.");
        llm.Peticiones.Single().FormatoJson.Should().BeFalse();
        llm.Peticiones.Single().Mensajes[0].Contenido.Should().Contain("Sprint activo: ninguno").And.Contain("¿Cómo va el sprint?");
        var guardada = _guardadas.Single();
        guardada.Tipo.Should().Be(TipoSugerencia.Chat);
        guardada.SalidaJson.Should().Be("{\"respuesta\":\"El sprint va bien.\"}");
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SugerirEstimacion_SinJustificacion_NoReintentaYUsaElTextoPorDefecto()
    {
        var historia = Historia.Crear(_proyecto.Id, "Login", "Como usuario quiero entrar", Prioridad.Alta, null, 1);
        var llm = new LlmGuionado("{ \"puntos\": 5, \"justificacion\": \"\" }");

        var dto = await Servicio(llm).SugerirEstimacionAsync(historia);

        dto.Puntos.Should().Be(5);
        dto.Justificacion.Should().Be(RespuestasIa.JustificacionPorDefecto);
        llm.Peticiones.Should().ContainSingle("una justificación vacía ya no provoca reintento ni 502 (A-01)");
        llm.Peticiones[0].Mensajes[0].Contenido.Should().Contain("Nunca la dejes vacía").And.NotContain("\"justificacion\": \"\"");
    }

    [Fact]
    public async Task Chat_ConSprintActivo_IncluyeElPorcentajeDeAvanceCalculado()
    {
        var sprint = Sprint.Crear(_proyecto.Id, "Sprint 2", "Tablero", new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 20));
        var hecha = Historia.Crear(_proyecto.Id, "Kanban", null, Prioridad.Alta, null, 1);
        var pendiente = Historia.Crear(_proyecto.Id, "Burndown", null, Prioridad.Media, null, 2);
        hecha.Estimar(13);
        pendiente.Estimar(8);
        sprint.AgregarHistoria(hecha);
        sprint.AgregarHistoria(pendiente);
        foreach (var estado in new[] { EstadoHistoria.EnProgreso, EstadoHistoria.EnRevision, EstadoHistoria.Hecho })
        {
            hecha.CambiarEstado(estado, Guid.NewGuid());
        }

        _sprints.Setup(r => r.ObtenerActivoAsync(_proyecto.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sprint);
        _historias.Setup(r => r.ListarPorSprintAsync(sprint.Id, It.IsAny<CancellationToken>())).ReturnsAsync([hecha, pendiente]);
        var llm = new LlmGuionado("Va bien.");

        await foreach (var _ in Servicio(llm).ChatAsync(_proyecto, "¿Cómo va el sprint activo?"))
        {
        }

        llm.Peticiones.Single().Mensajes[0].Contenido.Should()
            .Contain("Puntos del sprint: 21 comprometidos, 13 terminados.")
            .And.Contain("Avance del sprint: 62 % de los puntos terminados.");
    }
}
