using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Genera de 3 a 6 historias desde una idea. Rol: Product Owner. No guarda historias (RN-10).</summary>
public sealed record GenerarHistoriasCommand(Guid ProyectoId, string Idea) : IRequest<SugerenciaHistoriasDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class GenerarHistoriasValidator : AbstractValidator<GenerarHistoriasCommand>
{
    public GenerarHistoriasValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Idea)
            .NotEmpty().WithMessage("Describe la idea para generar historias.")
            .MinimumLength(10).WithMessage("La idea es muy corta: describe al menos en una frase qué quieres.")
            .MaximumLength(IaComun.TextoMaximo);
    }
}

public sealed class GenerarHistoriasHandler : IRequestHandler<GenerarHistoriasCommand, SugerenciaHistoriasDto>
{
    private readonly IAsistenteIaService _asistente;
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;

    public GenerarHistoriasHandler(IAsistenteIaService asistente, IProyectoRepository proyectos, IAutorizacionProyecto autorizacion)
    {
        _asistente = asistente;
        _proyectos = proyectos;
        _autorizacion = autorizacion;
    }

    public async Task<SugerenciaHistoriasDto> Handle(GenerarHistoriasCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);
        var proyecto = await IaComun.ObtenerProyectoAsync(_proyectos, request.ProyectoId, cancellationToken);
        return await _asistente.GenerarHistoriasAsync(proyecto, request.Idea, cancellationToken);
    }
}
