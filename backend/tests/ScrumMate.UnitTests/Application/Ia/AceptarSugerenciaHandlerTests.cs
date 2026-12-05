using FluentValidation;
using Moq;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Ia;
using ScrumMate.Application.IA;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Ia;

public class AceptarSugerenciaHandlerTests
{
    private readonly Mock<ISugerenciaIaRepository> _sugerencias = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly List<Historia> _creadas = [];
    private readonly Guid _proyectoId = Guid.NewGuid();

    public AceptarSugerenciaHandlerTests()
    {
        _historias.Setup(r => r.SiguienteOrdenAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync(7);
        _historias.Setup(r => r.AgregarAsync(It.IsAny<Historia>(), It.IsAny<CancellationToken>()))
            .Callback<Historia, CancellationToken>((h, _) => _creadas.Add(h));
    }

    private SugerenciaIa Sugerencia(TipoSugerencia tipo, string salida, Guid? objetivo = null)
    {
        var sugerencia = SugerenciaIa.Crear(_proyectoId, Guid.NewGuid(), tipo, objetivo, "entrada", salida, "qwen2.5:3b", 100);
        _sugerencias.Setup(r => r.ObtenerPorIdAsync(sugerencia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(sugerencia);
        return sugerencia;
    }

    private Historia Historia()
    {
        var historia = ScrumMate.Domain.Entities.Historia.Crear(_proyectoId, "Login", null, Prioridad.Alta, null, 1);
        _historias.Setup(r => r.ObtenerConCriteriosAsync(historia.Id, It.IsAny<CancellationToken>())).ReturnsAsync(historia);
        return historia;
    }

    private AceptarSugerenciaHandler Handler() =>
        new(_sugerencias.Object, _historias.Object, new LlmRespuestaValidator(), _autorizacion.Object, _unitOfWork.Object);

    private const string DosHistorias =
        "{\"historias\":[" +
        "{\"titulo\":\"Iniciar sesión\",\"comoUn\":\"usuario\",\"quiero\":\"entrar\",\"para\":\"ver mis proyectos\",\"prioridad\":\"Alta\"}," +
        "{\"titulo\":\"Cerrar sesión\",\"comoUn\":\"usuario\",\"quiero\":\"salir\",\"para\":\"proteger mi cuenta\",\"prioridad\":\"Baja\"}]}";

    [Fact]
    public async Task Historias_LasCreaAlFinalDelBacklogYMarcaAceptada()
    {
        var sugerencia = Sugerencia(TipoSugerencia.Historias, DosHistorias);

        var resultado = await Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        _creadas.Select(h => (h.Titulo, h.OrdenBacklog, h.Prioridad)).Should().Equal(
            ("Iniciar sesión", 7, Prioridad.Alta), ("Cerrar sesión", 8, Prioridad.Baja));
        _creadas[0].Descripcion.Should().Be("Como usuario, quiero entrar para ver mis proyectos.");
        resultado.IdsCreados.Should().Equal(_creadas.Select(h => h.Id));
        sugerencia.Aceptada.Should().BeTrue();
        _autorizacion.Verify(a => a.ExigirRolAsync(_proyectoId, It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Single() == RolProyecto.ProductOwner), It.IsAny<CancellationToken>()));
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Historias_ConVersionEditada_SoloCreaLasElegidas()
    {
        var sugerencia = Sugerencia(TipoSugerencia.Historias, DosHistorias);
        const string editada = "{\"historias\":[{\"titulo\":\"Iniciar sesión con Google\",\"comoUn\":\"usuario\",\"quiero\":\"entrar\",\"para\":\"no recordar claves\",\"prioridad\":\"Media\"}]}";

        await Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, editada), CancellationToken.None);

        _creadas.Should().ContainSingle().Which.Titulo.Should().Be("Iniciar sesión con Google");
        sugerencia.SalidaJson.Should().Contain("Google");
    }

    [Fact]
    public async Task VersionEditadaInvalida_Lanza400YNoCreaNada()
    {
        var sugerencia = Sugerencia(TipoSugerencia.Historias, DosHistorias);

        var accion = () => Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, "{\"historias\":[{\"titulo\":\"\"}]}"), CancellationToken.None);

        await accion.Should().ThrowAsync<ValidationException>();
        _creadas.Should().BeEmpty();
        sugerencia.Aceptada.Should().BeNull();
    }

    [Fact]
    public async Task Criterios_LosAgregaALaHistoria()
    {
        var historia = Historia();
        var sugerencia = Sugerencia(TipoSugerencia.Criterios,
            "{\"criterios\":[{\"dado\":\"credenciales válidas\",\"cuando\":\"entro\",\"entonces\":\"veo mis proyectos\"}]}", historia.Id);

        var resultado = await Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        historia.Criterios.Should().ContainSingle().Which.Dado.Should().Be("credenciales válidas");
        resultado.IdsCreados.Should().Equal(historia.Criterios.Single().Id);
    }

    [Fact]
    public async Task Estimacion_EstimaLaHistoriaYSoloExigeSerMiembro()
    {
        var historia = Historia();
        var sugerencia = Sugerencia(TipoSugerencia.Estimacion, "{\"puntos\":8,\"justificacion\":\"Integra varios módulos.\"}", historia.Id);

        var resultado = await Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        historia.Puntos.Should().Be(8);
        resultado.PuntosAplicados.Should().Be(8);
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
        _autorizacion.Verify(a => a.ExigirRolAsync(It.IsAny<Guid>(), It.IsAny<IReadOnlyCollection<RolProyecto>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResumenDeSprint_NoSeAcepta()
    {
        var sugerencia = Sugerencia(TipoSugerencia.ResumenSprint, "{\"avance\":\"ok\"}");

        var accion = () => Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        (await accion.Should().ThrowAsync<ReglaNegocioException>()).Which.Codigo.Should().Be("SUGERENCIA-NO-ACEPTABLE");
    }

    [Fact]
    public async Task YaAceptada_LanzaRN10YNoDuplica()
    {
        var sugerencia = Sugerencia(TipoSugerencia.Historias, DosHistorias);
        await Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        var accion = () => Handler().Handle(new AceptarSugerenciaCommand(sugerencia.Id, null), CancellationToken.None);

        (await accion.Should().ThrowAsync<ReglaNegocioException>()).Which.Codigo.Should().Be(ReglasNegocio.SugerenciaRequiereAceptacion);
        _creadas.Should().HaveCount(2);
    }
}
