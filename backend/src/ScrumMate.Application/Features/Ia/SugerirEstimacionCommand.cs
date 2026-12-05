using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Sugiere puntos Fibonacci con justificación. Rol: miembro. No estima la historia (RN-10).</summary>
public sealed record SugerirEstimacionCommand(Guid HistoriaId) : IRequest<EstimacionSugeridaDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class SugerirEstimacionValidator : AbstractValidator<SugerirEstimacionCommand>
{
    public SugerirEstimacionValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
    }
}

public sealed class SugerirEstimacionHandler : IRequestHandler<SugerirEstimacionCommand, EstimacionSugeridaDto>
{
    private readonly IAsistenteIaService _asistente;
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public SugerirEstimacionHandler(IAsistenteIaService asistente, IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _asistente = asistente;
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<EstimacionSugeridaDto> Handle(SugerirEstimacionCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirMiembroAsync(historia.ProyectoId, cancellationToken);
        return await _asistente.SugerirEstimacionAsync(historia, cancellationToken);
    }
}
