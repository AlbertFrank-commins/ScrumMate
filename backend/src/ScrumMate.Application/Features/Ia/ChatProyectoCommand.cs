using System.Runtime.CompilerServices;
using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.IA;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Chat del proyecto con respuesta en streaming (SSE). Rol: miembro.</summary>
public sealed record ChatProyectoCommand(Guid ProyectoId, string Pregunta) : IStreamRequest<string>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class ChatProyectoValidator : AbstractValidator<ChatProyectoCommand>
{
    public ChatProyectoValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Pregunta)
            .NotEmpty().WithMessage("Escribe una pregunta.")
            .MaximumLength(IaComun.TextoMaximo);
    }
}

public sealed class ChatProyectoHandler : IStreamRequestHandler<ChatProyectoCommand, string>
{
    private readonly IAsistenteIaService _asistente;
    private readonly IProyectoRepository _proyectos;
    private readonly IAutorizacionProyecto _autorizacion;

    public ChatProyectoHandler(IAsistenteIaService asistente, IProyectoRepository proyectos, IAutorizacionProyecto autorizacion)
    {
        _asistente = asistente;
        _proyectos = proyectos;
        _autorizacion = autorizacion;
    }

    /// <summary>La autorización corre en el primer MoveNextAsync, antes de que se envíe el primer fragmento.</summary>
    public async IAsyncEnumerable<string> Handle(ChatProyectoCommand request, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirMiembroAsync(request.ProyectoId, cancellationToken);
        var proyecto = await IaComun.ObtenerProyectoAsync(_proyectos, request.ProyectoId, cancellationToken);

        await foreach (var fragmento in _asistente.ChatAsync(proyecto, request.Pregunta, cancellationToken))
        {
            yield return fragmento;
        }
    }
}
