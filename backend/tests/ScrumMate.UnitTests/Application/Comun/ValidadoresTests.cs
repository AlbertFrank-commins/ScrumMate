using FluentValidation;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Ia;
using ScrumMate.Application.Features.Kanban;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Application.Features.Sprints;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Comun;

/// <summary>Reglas de entrada de los comandos que no tenían pruebas propias (400 en la API).</summary>
public class ValidadoresTests
{
    private static readonly Guid Id = Guid.NewGuid();

    private static void Valido<T>(IValidator<T> validador, T comando) =>
        validador.Validate(comando).IsValid.Should().BeTrue();

    private static void Invalido<T>(IValidator<T> validador, T comando, string campo) =>
        validador.Validate(comando).Errors.Select(e => e.PropertyName).Should().Contain(campo);

    [Fact]
    public void ActualizarHistoria()
    {
        var v = new ActualizarHistoriaValidator();
        Valido(v, new ActualizarHistoriaCommand(Id, "Título", null, Prioridad.Alta, null));
        Invalido(v, new ActualizarHistoriaCommand(Id, "", null, Prioridad.Alta, null), "Titulo");
        Invalido(v, new ActualizarHistoriaCommand(Guid.Empty, "Título", null, Prioridad.Alta, null), "HistoriaId");
        Invalido(v, new ActualizarHistoriaCommand(Id, "Título", null, (Prioridad)9, null), "Prioridad");
    }

    [Fact]
    public void AgregarCriterio()
    {
        var v = new AgregarCriterioValidator();
        Valido(v, new AgregarCriterioCommand(Id, "dado", "cuando", "entonces"));
        Invalido(v, new AgregarCriterioCommand(Id, "", "cuando", "entonces"), "Dado");
        Invalido(v, new AgregarCriterioCommand(Id, "dado", " ", "entonces"), "Cuando");
        Invalido(v, new AgregarCriterioCommand(Id, "dado", "cuando", ""), "Entonces");
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("#1a2B3c", true)]
    [InlineData("rojo", false)]
    [InlineData("#12345", false)]
    public void CrearEpica_Color(string? color, bool valido)
    {
        var resultado = new CrearEpicaValidator().Validate(new CrearEpicaCommand(Id, "Épica", null, color));

        resultado.IsValid.Should().Be(valido);
    }

    [Fact]
    public void CrearEpica_SinTitulo()
    {
        Invalido(new CrearEpicaValidator(), new CrearEpicaCommand(Id, "", null, null), "Titulo");
    }

    [Fact]
    public void ComandosQueSoloPidenIds()
    {
        Invalido(new EliminarHistoriaValidator(), new EliminarHistoriaCommand(Guid.Empty), "HistoriaId");
        Valido(new EliminarHistoriaValidator(), new EliminarHistoriaCommand(Id));
        Invalido(new QuitarHistoriaDeSprintValidator(), new QuitarHistoriaDeSprintCommand(Guid.Empty, Id), "SprintId");
        Invalido(new QuitarHistoriaDeSprintValidator(), new QuitarHistoriaDeSprintCommand(Id, Guid.Empty), "HistoriaId");
        Invalido(new CerrarSprintValidator(), new CerrarSprintCommand(Guid.Empty), "SprintId");
        Invalido(new MarcarCriterioValidator(), new MarcarCriterioCommand(Guid.Empty, true), "CriterioId");
        Invalido(new RechazarSugerenciaValidator(), new RechazarSugerenciaCommand(Guid.Empty), "SugerenciaId");
        Invalido(new ResumirSprintValidator(), new ResumirSprintCommand(Guid.Empty), "SprintId");
        Invalido(new GenerarCriteriosValidator(), new GenerarCriteriosCommand(Guid.Empty), "HistoriaId");
        Invalido(new SugerirEstimacionValidator(), new SugerirEstimacionCommand(Guid.Empty), "HistoriaId");
        Valido(new SugerirEstimacionValidator(), new SugerirEstimacionCommand(Id));
    }

    [Fact]
    public void CambiarRolMiembro()
    {
        var v = new CambiarRolMiembroValidator();
        Valido(v, new CambiarRolMiembroCommand(Id, Id, RolProyecto.ScrumMaster));
        Invalido(v, new CambiarRolMiembroCommand(Id, Guid.Empty, RolProyecto.ScrumMaster), "UsuarioId");
        Invalido(v, new CambiarRolMiembroCommand(Id, Id, (RolProyecto)7), "Rol");
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("corta", false)]
    [InlineData("Quiero detectar historias bloqueadas", true)]
    public void GenerarHistorias_IdeaDeAlMenos10Caracteres(string idea, bool valido)
    {
        new GenerarHistoriasValidator().Validate(new GenerarHistoriasCommand(Id, idea)).IsValid.Should().Be(valido);
    }

    [Fact]
    public void ChatProyecto()
    {
        var v = new ChatProyectoValidator();
        Valido(v, new ChatProyectoCommand(Id, "¿Cómo va el sprint?"));
        Invalido(v, new ChatProyectoCommand(Id, ""), "Pregunta");
        Invalido(v, new ChatProyectoCommand(Guid.Empty, "Hola"), "ProyectoId");
    }
}
