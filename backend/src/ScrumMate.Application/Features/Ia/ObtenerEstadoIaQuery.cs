using MediatR;
using ScrumMate.Application.IA;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Dice si el asistente de IA está listo. El frontend lo usa para activar o desactivar los botones de IA.</summary>
public sealed record ObtenerEstadoIaQuery : IRequest<EstadoIaDto>;

public sealed record EstadoIaDto(bool Disponible, string Modelo, string Mensaje);

public sealed class ObtenerEstadoIaHandler : IRequestHandler<ObtenerEstadoIaQuery, EstadoIaDto>
{
    private readonly ILlmProvider _llm;

    public ObtenerEstadoIaHandler(ILlmProvider llm)
    {
        _llm = llm;
    }

    public async Task<EstadoIaDto> Handle(ObtenerEstadoIaQuery request, CancellationToken cancellationToken)
    {
        var estado = await _llm.ComprobarAsync(cancellationToken);
        return new EstadoIaDto(estado.Disponible, estado.Modelo, estado.Mensaje);
    }
}
