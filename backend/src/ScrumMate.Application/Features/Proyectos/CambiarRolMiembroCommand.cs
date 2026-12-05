using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Cambia el rol de un miembro. Rol: Product Owner. RN-09.</summary>
public sealed record CambiarRolMiembroCommand(Guid ProyectoId, Guid UsuarioId, RolProyecto Rol) : IRequest;

public sealed class CambiarRolMiembroValidator : AbstractValidator<CambiarRolMiembroCommand>
{
    public CambiarRolMiembroValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Rol).IsInEnum().WithMessage("El rol no es válido.");
    }
}

public sealed class CambiarRolMiembroHandler : IRequestHandler<CambiarRolMiembroCommand>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CambiarRolMiembroHandler(IProyectoRepository proyectos, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CambiarRolMiembroCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, [RolProyecto.ProductOwner], cancellationToken);

        var proyecto = await _proyectos.ObtenerConMiembrosAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        proyecto.CambiarRolMiembro(request.UsuarioId, request.Rol);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
