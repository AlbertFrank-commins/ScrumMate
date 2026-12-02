using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Cierra el sprint. Rol: Scrum Master (RN-03). RN-06: las historias sin terminar vuelven al backlog.</summary>
public sealed record CerrarSprintCommand(Guid SprintId) : IRequest;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class CerrarSprintValidator : AbstractValidator<CerrarSprintCommand>
{
    public CerrarSprintValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty();
    }
}

public sealed class CerrarSprintHandler : IRequestHandler<CerrarSprintCommand>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CerrarSprintHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CerrarSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await SprintsComun.ObtenerSprintAsync(_sprints, request.SprintId, conHistorias: true, cancellationToken);
        await _autorizacion.ExigirRolAsync(sprint.ProyectoId, SprintsComun.SoloScrumMaster, cancellationToken);

        sprint.Cerrar();
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
