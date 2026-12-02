using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;

namespace ScrumMate.Application.Features.Kanban;

/// <summary>Marca un criterio como cumplido o no. Rol: miembro. RN-07.</summary>
public sealed record MarcarCriterioCommand(Guid CriterioId, bool Cumplido) : IRequest<CriterioDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class MarcarCriterioValidator : AbstractValidator<MarcarCriterioCommand>
{
    public MarcarCriterioValidator()
    {
        RuleFor(x => x.CriterioId).NotEmpty();
    }
}

public sealed class MarcarCriterioHandler : IRequestHandler<MarcarCriterioCommand, CriterioDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public MarcarCriterioHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<CriterioDto> Handle(MarcarCriterioCommand request, CancellationToken cancellationToken)
    {
        var criterio = await _historias.ObtenerCriterioPorIdAsync(request.CriterioId, cancellationToken)
            ?? throw new NoEncontradoException("Criterio", request.CriterioId);

        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, criterio.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);

        var marcado = historia.MarcarCriterio(request.CriterioId, request.Cumplido);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return marcado.ADto();
    }
}
