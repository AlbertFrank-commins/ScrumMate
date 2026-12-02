using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Inicia el sprint. Rol: Scrum Master (RN-03). RN-01.</summary>
public sealed record IniciarSprintCommand(Guid SprintId) : IRequest;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class IniciarSprintValidator : AbstractValidator<IniciarSprintCommand>
{
    public IniciarSprintValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty();
    }
}

public sealed class IniciarSprintHandler : IRequestHandler<IniciarSprintCommand>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public IniciarSprintHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(IniciarSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await SprintsComun.ObtenerSprintAsync(_sprints, request.SprintId, conHistorias: false, cancellationToken);
        await _autorizacion.ExigirRolAsync(sprint.ProyectoId, SprintsComun.SoloScrumMaster, cancellationToken);

        var activo = await _sprints.ObtenerActivoAsync(sprint.ProyectoId, cancellationToken);
        sprint.Iniciar(existeOtroSprintActivo: activo is not null && activo.Id != sprint.Id);

        // Si otra petición inició un sprint a la vez, el índice único responde con RN-01 (ver UnitOfWork).
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
