using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Backlog;

internal static class BacklogMapeos
{
    public static EpicaDto ADto(this Epica epica) => new(epica.Id, epica.Titulo, epica.Descripcion, epica.Color);

    public static HistoriaDto ADto(this Historia historia) => new(
        historia.Id,
        historia.Titulo,
        historia.Descripcion,
        historia.Prioridad,
        historia.Puntos,
        historia.Estado,
        historia.OrdenBacklog,
        historia.EpicaId,
        historia.SprintId,
        historia.AsignadoAId);

    public static CriterioDto ADto(this CriterioAceptacion criterio) =>
        new(criterio.Id, criterio.Dado, criterio.Cuando, criterio.Entonces, criterio.Cumplido);

    public static HistoriaDetalleDto ADetalle(this Historia historia) => new(
        historia.ADto(),
        historia.Criterios.OrderBy(c => c.CreadoEn).Select(c => c.ADto()).ToList());
}
