using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Elimina una historia que no está en ningún sprint. Rol: Product Owner (RN-02).</summary>
public sealed record EliminarHistoriaCommand(Guid HistoriaId) : IRequest;

public sealed class EliminarHistoriaValidator : AbstractValidator<EliminarHistoriaCommand>
{
    public EliminarHistoriaValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
    }
}

public sealed class EliminarHistoriaHandler : IRequestHandler<EliminarHistoriaCommand>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarHistoriaHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(EliminarHistoriaCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: false, cancellationToken);
        await _autorizacion.ExigirRolAsync(historia.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);

        if (historia.SprintId is not null)
        {
            throw new ConflictoException("La historia está en un sprint. Quítala del sprint antes de eliminarla.");
        }

        _historias.Eliminar(historia);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
