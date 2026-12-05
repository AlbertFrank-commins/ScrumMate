using System.Runtime.CompilerServices;
using FluentValidation;
using MediatR;

namespace ScrumMate.Application.Common.Behaviors;

/// <summary>Igual que ValidationBehavior, pero para las peticiones en streaming (el chat de IA).</summary>
public sealed class StreamValidationBehavior<TRequest, TResponse> : IStreamPipelineBehavior<TRequest, TResponse>
    where TRequest : IStreamRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public StreamValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async IAsyncEnumerable<TResponse> Handle(TRequest request, StreamHandlerDelegate<TResponse> next, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var contexto = new ValidationContext<TRequest>(request);
        foreach (var validador in _validators)
        {
            var resultado = await validador.ValidateAsync(contexto, cancellationToken);
            if (!resultado.IsValid)
            {
                throw new ValidationException(resultado.Errors);
            }
        }

        await foreach (var elemento in next().WithCancellation(cancellationToken))
        {
            yield return elemento;
        }
    }
}
