using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Crea una épica. Rol: Product Owner (RN-02).</summary>
public sealed record CrearEpicaCommand(Guid ProyectoId, string Titulo, string? Descripcion, string? Color) : IRequest<EpicaDto>;

public sealed class CrearEpicaValidator : AbstractValidator<CrearEpicaCommand>
{
    public CrearEpicaValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("El título de la épica es obligatorio.").MaximumLength(Epica.TituloMaximo);
        RuleFor(x => x.Color).Matches("^#[0-9A-Fa-f]{6}$").When(x => !string.IsNullOrWhiteSpace(x.Color))
            .WithMessage("El color debe tener el formato #RRGGBB.");
    }
}

public sealed class CrearEpicaHandler : IRequestHandler<CrearEpicaCommand, EpicaDto>
{
    private readonly IEpicaRepository _epicas;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CrearEpicaHandler(IEpicaRepository epicas, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _epicas = epicas;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<EpicaDto> Handle(CrearEpicaCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);

        var epica = Epica.Crear(request.ProyectoId, request.Titulo, request.Descripcion, request.Color);
        await _epicas.AgregarAsync(epica, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return epica.ADto();
    }
}
