using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Propone criterios Dado / Cuando / Entonces. Rol: Product Owner. No los guarda (RN-10).</summary>
public sealed record GenerarCriteriosCommand(Guid HistoriaId) : IRequest<SugerenciaCriteriosDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class GenerarCriteriosValidator : AbstractValidator<GenerarCriteriosCommand>
{
    public GenerarCriteriosValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
    }
}

public sealed class GenerarCriteriosHandler : IRequestHandler<GenerarCriteriosCommand, SugerenciaCriteriosDto>
{
    private readonly IAsistenteIaService _asistente;
    private readonly IHistoriaRepository _historias;
    private readonly IAutorizacionProyecto _autorizacion;

    public GenerarCriteriosHandler(IAsistenteIaService asistente, IHistoriaRepository historias, IAutorizacionProyecto autorizacion)
    {
        _asistente = asistente;
        _historias = historias;
        _autorizacion = autorizacion;
    }

    public async Task<SugerenciaCriteriosDto> Handle(GenerarCriteriosCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: true, cancellationToken);
        await _autorizacion.ExigirRolAsync(historia.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);
        return await _asistente.GenerarCriteriosAsync(historia, cancellationToken);
    }
}
