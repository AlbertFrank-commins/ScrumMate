using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Kanban;

/// <summary>Una columna del tablero con la suma de puntos de sus historias.</summary>
public sealed record ColumnaDto(EstadoHistoria Estado, int Puntos, IReadOnlyList<HistoriaDto> Historias);

public sealed record TableroDto(Guid SprintId, IReadOnlyList<ColumnaDto> Columnas);
