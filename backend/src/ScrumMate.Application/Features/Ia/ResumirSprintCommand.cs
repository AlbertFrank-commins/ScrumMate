using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Resume avance, bloqueos y riesgos del sprint. Rol: miembro. Es informativo: no se acepta.</summary>
public sealed record ResumirSprintCommand(Guid SprintId) : IRequest<ResumenSprintDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class ResumirSprintValidator : AbstractValidator<ResumirSprintCommand>
{
    public ResumirSprintValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty();
    }
}

public sealed class ResumirSprintHandler : IRequestHandler<ResumirSprintCommand, ResumenSprintDto>
{
    private readonly IAsistenteIaService _asistente;
    private readonly ISprintRepository _sprints;
    private readonly IAutorizacionProyecto _autorizacion;

    public ResumirSprintHandler(IAsistenteIaService asistente, ISprintRepository sprints, IAutorizacionProyecto autorizacion)
    {
        _asistente = asistente;
        _sprints = sprints;
        _autorizacion = autorizacion;
    }

    public async Task<ResumenSprintDto> Handle(ResumirSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.ObtenerPorIdAsync(request.SprintId, cancellationToken)
            ?? throw new NoEncontradoException("Sprint", request.SprintId);
        await _autorizacion.ExigirMiembroAsync(sprint.ProyectoId, cancellationToken);
        return await _asistente.ResumirSprintAsync(sprint, cancellationToken);
    }
}
