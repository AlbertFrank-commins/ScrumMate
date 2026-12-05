using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Sprints;

/// <summary>Crea un sprint planificado. Rol: Scrum Master (RN-03). RN-08 se valida en Sprint.Crear.</summary>
public sealed record CrearSprintCommand(Guid ProyectoId, string Nombre, string? Meta, DateOnly FechaInicio, DateOnly FechaFin) : IRequest<Guid>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class CrearSprintValidator : AbstractValidator<CrearSprintCommand>
{
    public CrearSprintValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre del sprint es obligatorio.").MaximumLength(Sprint.NombreMaximo);
        RuleFor(x => x.Meta).MaximumLength(Sprint.MetaMaxima);
        RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("La fecha de inicio es obligatoria.");
        RuleFor(x => x.FechaFin).NotEmpty().WithMessage("La fecha de fin es obligatoria.");
    }
}

public sealed class CrearSprintHandler : IRequestHandler<CrearSprintCommand, Guid>
{
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CrearSprintHandler(ISprintRepository sprints, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CrearSprintCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, SprintsComun.SoloScrumMaster, cancellationToken);

        var sprint = Sprint.Crear(request.ProyectoId, request.Nombre, request.Meta, request.FechaInicio, request.FechaFin);

        await _sprints.AgregarAsync(sprint, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return sprint.Id;
    }
}
