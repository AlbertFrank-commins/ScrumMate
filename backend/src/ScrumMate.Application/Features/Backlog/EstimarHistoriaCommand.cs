using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Asigna puntos Fibonacci. Rol: cualquier miembro (el equipo estima). RN-04.</summary>
public sealed record EstimarHistoriaCommand(Guid HistoriaId, int Puntos) : IRequest<HistoriaDto>;

public sealed class EstimarHistoriaValidator : AbstractValidator<EstimarHistoriaCommand>
{
    public EstimarHistoriaValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
    }
}

public sealed class EstimarHistoriaHandler : IRequestHandler<EstimarHistoriaCommand, HistoriaDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public EstimarHistoriaHandler(IHistoriaRepository historias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<HistoriaDto> Handle(EstimarHistoriaCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: false, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);

        historia.Estimar(request.Puntos);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return historia.ADto();
    }
}
