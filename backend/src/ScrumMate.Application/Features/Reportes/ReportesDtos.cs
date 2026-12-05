using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Reportes;

/// <summary>Un día del burndown. PuntosRestantes es null en días que aún no han llegado.</summary>
public sealed record PuntoBurndownDto(DateOnly Fecha, int? PuntosRestantes, decimal PuntosIdeales);

public sealed record BurndownDto(Guid SprintId, EstadoSprint Estado, int PuntosTotales, IReadOnlyList<PuntoBurndownDto> Puntos);

public sealed record VelocidadDto(Guid SprintId, string Sprint, int Comprometidos, int Completados);

public sealed record ResumenEstadosDto(int PorHacer, int EnProgreso, int EnRevision, int Hecho)
{
    public int Total => PorHacer + EnProgreso + EnRevision + Hecho;
}
