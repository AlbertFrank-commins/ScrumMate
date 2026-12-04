using ScrumMate.Application.Features.Reportes;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Reportes;

public class BurndownTests
{
    private static readonly Guid ProyectoId = Guid.NewGuid();
    private static readonly Guid Usuario = Guid.NewGuid();
    private static readonly DateOnly Inicio = new(2026, 12, 7);

    /// <summary>Sprint de 7 días (6 intervalos) con una historia de 5 puntos y otra de 3.</summary>
    private static (Sprint Sprint, Historia A, Historia B) SprintConDosHistorias()
    {
        var sprint = Sprint.Crear(ProyectoId, "Sprint", null, Inicio, Inicio.AddDays(6));
        var a = Historia.Crear(ProyectoId, "A", null, Prioridad.Alta, null, 1);
        var b = Historia.Crear(ProyectoId, "B", null, Prioridad.Media, null, 2);
        a.Estimar(5);
        b.Estimar(3);
        sprint.AgregarHistoria(a);
        sprint.AgregarHistoria(b);
        return (sprint, a, b);
    }

    /// <summary>Mueve la historia y fecha el último cambio del historial en el día indicado del sprint.</summary>
    private static void Mover(Historia historia, EstadoHistoria estado, int dia)
    {
        historia.CambiarEstado(estado, Usuario);
        var cambio = historia.Historial.Last();
        typeof(HistorialEstado).GetProperty(nameof(HistorialEstado.Fecha))!
            .SetValue(cambio, Inicio.AddDays(dia).ToDateTime(new TimeOnly(15, 0), DateTimeKind.Utc));
    }

    private static List<HistorialEstado> Historial(params Historia[] historias) =>
        historias.SelectMany(h => h.Historial).ToList();

    [Fact]
    public void SprintPlanificado_SinRestantesYConLineaIdeal()
    {
        var (sprint, a, b) = SprintConDosHistorias();

        var burndown = Burndown.Calcular(sprint, Historial(a, b), Inicio.AddDays(3));

        burndown.PuntosTotales.Should().Be(8);
        burndown.Puntos.Should().HaveCount(7);
        burndown.Puntos.Should().OnlyContain(p => p.PuntosRestantes == null);
        burndown.Puntos[0].PuntosIdeales.Should().Be(8);
        burndown.Puntos[3].PuntosIdeales.Should().Be(4);
        burndown.Puntos[^1].PuntosIdeales.Should().Be(0);
    }

    [Fact]
    public void SprintActivo_RestaLoTerminadoYDejaVaciosLosDiasFuturos()
    {
        var (sprint, a, b) = SprintConDosHistorias();
        sprint.Iniciar(false);
        Mover(a, EstadoHistoria.EnRevision, 0);
        Mover(a, EstadoHistoria.Hecho, 1);
        Mover(b, EstadoHistoria.EnProgreso, 2);

        var burndown = Burndown.Calcular(sprint, Historial(a, b), hoy: Inicio.AddDays(3));

        burndown.Puntos.Select(p => p.PuntosRestantes).Should().Equal(8, 3, 3, 3, null, null, null);
    }

    [Fact]
    public void HistoriaReabierta_VuelveASumar()
    {
        var (sprint, a, b) = SprintConDosHistorias();
        sprint.Iniciar(false);
        Mover(a, EstadoHistoria.EnRevision, 0);
        Mover(a, EstadoHistoria.Hecho, 1);
        Mover(a, EstadoHistoria.EnProgreso, 2);

        var burndown = Burndown.Calcular(sprint, Historial(a, b), hoy: Inicio.AddDays(2));

        burndown.Puntos.Take(3).Select(p => p.PuntosRestantes).Should().Equal(8, 3, 8);
    }

    [Fact]
    public void SprintCerrado_UsaLosPuntosAlCierreYLlenaTodosLosDias()
    {
        var (sprint, a, b) = SprintConDosHistorias();
        sprint.Iniciar(false);
        Mover(a, EstadoHistoria.EnRevision, 1);
        Mover(a, EstadoHistoria.Hecho, 2);
        sprint.Cerrar();

        var burndown = Burndown.Calcular(sprint, Historial(a, b), hoy: Inicio.AddDays(30));

        b.SprintId.Should().BeNull();
        burndown.PuntosTotales.Should().Be(8);
        burndown.Puntos.Select(p => p.PuntosRestantes).Should().Equal(8, 8, 3, 3, 3, 3, 3);
    }

    [Fact]
    public void SprintCerradoTarde_ElUltimoDiaIncluyeLoTerminadoDespuesDeLaFechaFin()
    {
        var (sprint, a, b) = SprintConDosHistorias();
        sprint.Iniciar(false);
        Mover(a, EstadoHistoria.EnRevision, 5);
        Mover(a, EstadoHistoria.Hecho, 9);
        sprint.Cerrar();

        var burndown = Burndown.Calcular(sprint, Historial(a, b), hoy: Inicio.AddDays(30));

        burndown.Puntos.Select(p => p.PuntosRestantes).Should().Equal(8, 8, 8, 8, 8, 8, 3);
    }
}
