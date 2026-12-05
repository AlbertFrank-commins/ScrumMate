using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Actualiza nombre y descripción. Rol: Product Owner.</summary>
public sealed record ActualizarProyectoCommand(Guid ProyectoId, string Nombre, string? Descripcion) : IRequest;

public sealed class ActualizarProyectoValidator : AbstractValidator<ActualizarProyectoCommand>
{
    public ActualizarProyectoValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del proyecto es obligatorio.")
            .MaximumLength(Proyecto.NombreMaximo);
        RuleFor(x => x.Descripcion).MaximumLength(Proyecto.DescripcionMaxima);
    }
}

public sealed class ActualizarProyectoHandler : IRequestHandler<ActualizarProyectoCommand>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarProyectoHandler(IProyectoRepository proyectos, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ActualizarProyectoCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, [RolProyecto.ProductOwner], cancellationToken);

        var proyecto = await _proyectos.ObtenerPorIdAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        proyecto.Actualizar(request.Nombre, request.Descripcion);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
