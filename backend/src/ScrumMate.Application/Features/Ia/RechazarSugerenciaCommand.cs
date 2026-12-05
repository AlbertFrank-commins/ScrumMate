using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Ia;

/// <summary>Descarta una sugerencia sin crear nada; queda registrada como rechazada. Rol: miembro.</summary>
public sealed record RechazarSugerenciaCommand(Guid SugerenciaId) : IRequest;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class RechazarSugerenciaValidator : AbstractValidator<RechazarSugerenciaCommand>
{
    public RechazarSugerenciaValidator()
    {
        RuleFor(x => x.SugerenciaId).NotEmpty();
    }
}

public sealed class RechazarSugerenciaHandler : IRequestHandler<RechazarSugerenciaCommand>
{
    private readonly ISugerenciaIaRepository _sugerencias;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public RechazarSugerenciaHandler(ISugerenciaIaRepository sugerencias, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sugerencias = sugerencias;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RechazarSugerenciaCommand request, CancellationToken cancellationToken)
    {
        var sugerencia = await _sugerencias.ObtenerPorIdAsync(request.SugerenciaId, cancellationToken)
            ?? throw new NoEncontradoException("Sugerencia", request.SugerenciaId);
        await _autorizacion.ExigirMiembroAsync(sugerencia.ProyectoId, cancellationToken);

        sugerencia.Rechazar();
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
