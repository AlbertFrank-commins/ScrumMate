using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>
/// Guarda el nuevo orden del backlog: la lista debe traer todas las historias del proyecto, en el orden deseado.
/// Rol: Product Owner (RN-02).
/// </summary>
public sealed record ReordenarBacklogCommand(Guid ProyectoId, IReadOnlyList<Guid> HistoriaIds) : IRequest;

public sealed class ReordenarBacklogValidator : AbstractValidator<ReordenarBacklogCommand>
{
    public ReordenarBacklogValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.HistoriaIds)
            .NotEmpty().WithMessage("La lista de historias es obligatoria.")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("La lista tiene historias repetidas.");
    }
}

public sealed class ReordenarBacklogHandler : IRequestHandler<ReordenarBacklogCommand>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public ReordenarBacklogHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ReordenarBacklogCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);

        var historias = (await _historias.ListarBacklogAsync(request.ProyectoId, cancellationToken)).ToDictionary(h => h.Id);
        if (historias.Count != request.HistoriaIds.Count || request.HistoriaIds.Any(id => !historias.ContainsKey(id)))
        {
            throw new ConflictoException("La lista debe incluir exactamente todas las historias del proyecto. Recarga el backlog e inténtalo de nuevo.");
        }

        for (var i = 0; i < request.HistoriaIds.Count; i++)
        {
            historias[request.HistoriaIds[i]].CambiarOrden(i + 1);
        }

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
