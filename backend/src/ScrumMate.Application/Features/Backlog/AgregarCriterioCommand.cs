using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Agrega un criterio Dado / Cuando / Entonces. Rol: Product Owner.</summary>
public sealed record AgregarCriterioCommand(Guid HistoriaId, string Dado, string Cuando, string Entonces) : IRequest<CriterioDto>;

public sealed class AgregarCriterioValidator : AbstractValidator<AgregarCriterioCommand>
{
    public AgregarCriterioValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
        RuleFor(x => x.Dado).NotEmpty().WithMessage("\"Dado\" es obligatorio.").MaximumLength(CriterioAceptacion.TextoMaximo);
        RuleFor(x => x.Cuando).NotEmpty().WithMessage("\"Cuando\" es obligatorio.").MaximumLength(CriterioAceptacion.TextoMaximo);
        RuleFor(x => x.Entonces).NotEmpty().WithMessage("\"Entonces\" es obligatorio.").MaximumLength(CriterioAceptacion.TextoMaximo);
    }
}

public sealed class AgregarCriterioHandler : IRequestHandler<AgregarCriterioCommand, CriterioDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public AgregarCriterioHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<CriterioDto> Handle(AgregarCriterioCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirRolAsync(historia.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);

        var criterio = historia.AgregarCriterio(request.Dado, request.Cuando, request.Entonces);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return criterio.ADto();
    }
}
