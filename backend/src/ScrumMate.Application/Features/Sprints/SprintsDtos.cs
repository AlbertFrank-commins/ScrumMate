using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>
/// Sprint con sus puntos. PuntosComprometidos suma las historias que están en el sprint;
/// al cerrarlo, las no terminadas vuelven al backlog y solo quedan las Hecho.
/// </summary>
public sealed record SprintDto(
    Guid Id,
    string Nombre,
    string? Meta,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    EstadoSprint Estado,
    int PuntosComprometidos,
    int PuntosCompletados);
