using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Domain.Common;

namespace ScrumMate.Application.Features.Kanban;

/// <summary>Asigna un responsable (miembro del proyecto) o lo quita con null. Rol: miembro.</summary>
public sealed record AsignarHistoriaCommand(Guid HistoriaId, Guid? UsuarioId) : IRequest<HistoriaDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class AsignarHistoriaValidator : AbstractValidator<AsignarHistoriaCommand>
{
    public AsignarHistoriaValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEqual(Guid.Empty).WithMessage("El usuario no es válido.");
    }
}

public sealed class AsignarHistoriaHandler : IRequestHandler<AsignarHistoriaCommand, HistoriaDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public AsignarHistoriaHandler(IHistoriaRepository historias, IProyectoRepository proyectos, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _proyectos = proyectos;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<HistoriaDto> Handle(AsignarHistoriaCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: false, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);

        if (request.UsuarioId is { } usuarioId)
        {
            var proyecto = await _proyectos.ObtenerConMiembrosAsync(historia.ProyectoId, cancellationToken)
                ?? throw new NoEncontradoException("Proyecto", historia.ProyectoId);

            if (proyecto.ObtenerRol(usuarioId) is null)
            {
                throw new ReglaNegocioException("ASIGNADO-NO-MIEMBRO", "Solo se puede asignar la historia a un miembro del proyecto.");
            }
        }

        historia.AsignarA(request.UsuarioId);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return historia.ADto();
    }
}
