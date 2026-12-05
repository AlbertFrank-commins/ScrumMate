using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>
/// Quita un miembro del proyecto. Rol: Product Owner, o el propio miembro si quiere salir. RN-09.
/// </summary>
public sealed record QuitarMiembroCommand(Guid ProyectoId, Guid UsuarioId) : IRequest;

public sealed class QuitarMiembroValidator : AbstractValidator<QuitarMiembroCommand>
{
    public QuitarMiembroValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public sealed class QuitarMiembroHandler : IRequestHandler<QuitarMiembroCommand>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;

    public QuitarMiembroHandler(IProyectoRepository proyectos, IAutorizacionProyecto autorizacion, IUsuarioActual usuarioActual, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _autorizacion = autorizacion;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(QuitarMiembroCommand request, CancellationToken cancellationToken)
    {
        if (request.UsuarioId == _usuarioActual.Id)
        {
            await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);
        }
        else
        {
            await _autorizacion.ExigirRolAsync(request.ProyectoId, [RolProyecto.ProductOwner], cancellationToken);
        }

        var proyecto = await _proyectos.ObtenerConMiembrosAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        proyecto.QuitarMiembro(request.UsuarioId);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
