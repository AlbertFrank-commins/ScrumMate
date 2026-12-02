using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Elimina el proyecto con todo su contenido. Rol: Product Owner.</summary>
public sealed record EliminarProyectoCommand(Guid ProyectoId) : IRequest;

public sealed class EliminarProyectoValidator : AbstractValidator<EliminarProyectoCommand>
{
    public EliminarProyectoValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
    }
}

public sealed class EliminarProyectoHandler : IRequestHandler<EliminarProyectoCommand>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarProyectoHandler(IProyectoRepository proyectos, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(EliminarProyectoCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, [RolProyecto.ProductOwner], cancellationToken);

        var proyecto = await _proyectos.ObtenerPorIdAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        _proyectos.Eliminar(proyecto);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
