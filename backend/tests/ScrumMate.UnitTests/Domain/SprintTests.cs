using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Domain;

public class SprintTests
{
    private static readonly Guid ProyectoId = Guid.NewGuid();
    private static readonly DateOnly Lunes = new(2026, 12, 7);

    private static Sprint NuevoSprint(int dias = 14) =>
        Sprint.Crear(ProyectoId, "Sprint 1", "Login listo", Lunes, Lunes.AddDays(dias - 1));

    private static Historia HistoriaEstimada(int puntos = 5)
    {
        var historia = Historia.Crear(ProyectoId, "Historia", null, Prioridad.Media, null, 1);
        historia.Estimar(puntos);
        return historia;
    }

    private static void PonerEstado(Historia historia, EstadoHistoria estado)
    {
        var usuario = Guid.NewGuid();
        if (estado == EstadoHistoria.Hecho)
        {
            historia.CambiarEstado(EstadoHistoria.EnRevision, usuario);
        }

        historia.CambiarEstado(estado, usuario);
    }

    [Fact]
    public void Crear_DatosValidos_QuedaPlanificado()
    {
        var sprint = Sprint.Crear(ProyectoId, "  Sprint 1  ", "  ", Lunes, Lunes.AddDays(13));

        sprint.Nombre.Should().Be("Sprint 1");
        sprint.Meta.Should().BeNull();
        sprint.Estado.Should().Be(EstadoSprint.Planificado);
    }

    [Fact]
    public void Crear_ConFechaFinAnteriorAInicio_LanzaRN08()
    {
        var accion = () => Sprint.Crear(ProyectoId, "Sprint", null, Lunes, Lunes.AddDays(-1));

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.FechasSprintValidas);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(29)]
    public void Crear_DuracionFueraDeUnoACuatroSemanas_LanzaRN08(int dias)
    {
        var accion = () => NuevoSprint(dias);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.FechasSprintValidas);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(28)]
    public void Crear_DuracionEnElLimite_EsValida(int dias)
    {
        NuevoSprint(dias).Estado.Should().Be(EstadoSprint.Planificado);
    }

    [Fact]
    public void Iniciar_Planificado_QuedaActivo()
    {
        var sprint = NuevoSprint();

        sprint.Iniciar(existeOtroSprintActivo: false);

        sprint.Estado.Should().Be(EstadoSprint.Activo);
    }

    [Fact]
    public void Iniciar_ConOtroSprintActivo_LanzaRN01()
    {
        var sprint = NuevoSprint();

        var accion = () => sprint.Iniciar(existeOtroSprintActivo: true);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.UnSprintActivo);
        sprint.Estado.Should().Be(EstadoSprint.Planificado);
    }

    [Fact]
    public void Iniciar_YaActivo_Lanza()
    {
        var sprint = NuevoSprint();
        sprint.Iniciar(false);

        var accion = () => sprint.Iniciar(false);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("SPRINT-NO-PLANIFICADO");
    }

    [Fact]
    public void AgregarHistoria_SinPuntos_LanzaRN05()
    {
        var sprint = NuevoSprint();
        var historia = Historia.Crear(ProyectoId, "Sin estimar", null, Prioridad.Media, null, 1);

        var accion = () => sprint.AgregarHistoria(historia);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.HistoriaSinPuntosNoEntra);
        historia.SprintId.Should().BeNull();
        sprint.Historias.Should().BeEmpty();
    }

    [Fact]
    public void AgregarHistoria_Estimada_EntraYSumaPuntos()
    {
        var sprint = NuevoSprint();
        var historia = HistoriaEstimada(8);

        sprint.AgregarHistoria(historia);

        historia.SprintId.Should().Be(sprint.Id);
        sprint.PuntosComprometidos().Should().Be(8);
        sprint.PuntosCompletados().Should().Be(0);
    }

    [Fact]
    public void AgregarHistoria_DeOtroSprint_Lanza()
    {
        var historia = HistoriaEstimada();
        NuevoSprint().AgregarHistoria(historia);

        var accion = () => NuevoSprint().AgregarHistoria(historia);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("HISTORIA-EN-OTRO-SPRINT");
    }

    [Fact]
    public void QuitarHistoria_VuelveAlBacklogComoPorHacer()
    {
        var sprint = NuevoSprint();
        var historia = HistoriaEstimada();
        sprint.AgregarHistoria(historia);
        PonerEstado(historia, EstadoHistoria.EnProgreso);

        sprint.QuitarHistoria(historia);

        historia.SprintId.Should().BeNull();
        historia.Estado.Should().Be(EstadoHistoria.PorHacer);
        sprint.Historias.Should().BeEmpty();
    }

    [Fact]
    public void Cerrar_ConHistoriasEnRevision_LanzaRN06()
    {
        var sprint = NuevoSprint();
        var historia = HistoriaEstimada();
        sprint.AgregarHistoria(historia);
        sprint.Iniciar(false);
        PonerEstado(historia, EstadoHistoria.EnRevision);

        var accion = () => sprint.Cerrar();

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.CierreSprintConRevision);
        sprint.Estado.Should().Be(EstadoSprint.Activo);
        historia.SprintId.Should().Be(sprint.Id);
    }

    [Fact]
    public void Cerrar_DevuelveAlBacklogLasHistoriasNoTerminadas()
    {
        var sprint = NuevoSprint();
        var hecha = HistoriaEstimada(5);
        var enProgreso = HistoriaEstimada(3);
        var porHacer = HistoriaEstimada(2);
        sprint.AgregarHistoria(hecha);
        sprint.AgregarHistoria(enProgreso);
        sprint.AgregarHistoria(porHacer);
        sprint.Iniciar(false);
        PonerEstado(hecha, EstadoHistoria.Hecho);
        PonerEstado(enProgreso, EstadoHistoria.EnProgreso);

        sprint.Cerrar();

        sprint.Estado.Should().Be(EstadoSprint.Cerrado);
        sprint.Historias.Should().ContainSingle().Which.Should().Be(hecha);
        hecha.SprintId.Should().Be(sprint.Id);
        enProgreso.SprintId.Should().BeNull();
        enProgreso.Estado.Should().Be(EstadoHistoria.PorHacer);
        porHacer.SprintId.Should().BeNull();
        sprint.PuntosCompletados().Should().Be(5);
        sprint.PuntosComprometidosAlCierre.Should().Be(10);
        sprint.PuntosComprometidos().Should().Be(10);
    }

    [Fact]
    public void Cerrar_SinIniciar_Lanza()
    {
        var accion = () => NuevoSprint().Cerrar();

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("SPRINT-NO-ACTIVO");
    }

    [Fact]
    public void SprintCerrado_NoAdmiteHistorias()
    {
        var sprint = NuevoSprint();
        sprint.Iniciar(false);
        sprint.Cerrar();

        var accion = () => sprint.AgregarHistoria(HistoriaEstimada());

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("SPRINT-CERRADO");
    }
}
