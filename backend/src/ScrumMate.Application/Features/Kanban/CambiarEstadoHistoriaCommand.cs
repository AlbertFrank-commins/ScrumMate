using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Common;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Kanban;

/// <summary>Mueve la historia de columna en el tablero del sprint activo. Rol: miembro. RN-07.</summary>
public sealed record CambiarEstadoHistoriaCommand(Guid HistoriaId, EstadoHistoria NuevoEstado) : IRequest<HistoriaDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class CambiarEstadoHistoriaValidator : AbstractValidator<CambiarEstadoHistoriaCommand>
{
    public CambiarEstadoHistoriaValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
        RuleFor(x => x.NuevoEstado).IsInEnum().WithMessage("El estado no es válido.");
    }
}

public sealed class CambiarEstadoHistoriaHandler : IRequestHandler<CambiarEstadoHistoriaCommand, HistoriaDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly ISprintRepository _sprints;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CambiarEstadoHistoriaHandler(IHistoriaRepository historias, ISprintRepository sprints, IUsuarioActual usuarioActual, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _sprints = sprints;
        _usuarioActual = usuarioActual;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<HistoriaDto> Handle(CambiarEstadoHistoriaCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);

        if (historia.SprintId is { } sprintId)
        {
            var sprint = await _sprints.ObtenerPorIdAsync(sprintId, cancellationToken)
                ?? throw new NoEncontradoException("Sprint", sprintId);

            if (sprint.Estado != EstadoSprint.Activo)
            {
                throw new ReglaNegocioException("SPRINT-NO-ACTIVO",
                    $"El tablero solo se mueve con el sprint activo. Este sprint está {sprint.Estado}.");
            }
        }

        historia.CambiarEstado(request.NuevoEstado, _usuarioActual.Id);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return historia.ADto();
    }
}
