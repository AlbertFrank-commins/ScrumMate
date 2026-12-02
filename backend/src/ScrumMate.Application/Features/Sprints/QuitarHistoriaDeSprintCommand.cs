using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Devuelve una historia al backlog. Rol: Scrum Master (RN-03).</summary>
public sealed record QuitarHistoriaDeSprintCommand(Guid SprintId, Guid HistoriaId) : IRequest;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class QuitarHistoriaDeSprintValidator : AbstractValidator<QuitarHistoriaDeSprintCommand>
{
    public QuitarHistoriaDeSprintValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty();
        RuleFor(x => x.HistoriaId).NotEmpty();
    }
}

public sealed class QuitarHistoriaDeSprintHandler : IRequestHandler<QuitarHistoriaDeSprintCommand>
{
    private readonly ISprintRepository _sprints;
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public QuitarHistoriaDeSprintHandler(ISprintRepository sprints, IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(QuitarHistoriaDeSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await SprintsComun.ObtenerSprintAsync(_sprints, request.SprintId, conHistorias: true, cancellationToken);
        await _autorizacion.ExigirRolAsync(sprint.ProyectoId, SprintsComun.SoloScrumMaster, cancellationToken);

        var historia = await SprintsComun.ObtenerHistoriaDelProyectoAsync(_historias, request.HistoriaId, sprint.ProyectoId, cancellationToken);
        sprint.QuitarHistoria(historia);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
