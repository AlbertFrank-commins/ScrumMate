using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Crea una historia al final del backlog. Rol: Product Owner (RN-02).</summary>
public sealed record CrearHistoriaCommand(Guid ProyectoId, string Titulo, string? Descripcion, Prioridad Prioridad, Guid? EpicaId) : IRequest<HistoriaDto>;

public sealed class CrearHistoriaValidator : AbstractValidator<CrearHistoriaCommand>
{
    public CrearHistoriaValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("El título de la historia es obligatorio.").MaximumLength(Historia.TituloMaximo);
        RuleFor(x => x.Descripcion).MaximumLength(Historia.DescripcionMaxima);
        RuleFor(x => x.Prioridad).IsInEnum().WithMessage("La prioridad no es válida.");
    }
}

public sealed class CrearHistoriaHandler : IRequestHandler<CrearHistoriaCommand, HistoriaDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IEpicaRepository _epicas;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public CrearHistoriaHandler(IHistoriaRepository historias, IEpicaRepository epicas, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _epicas = epicas;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<HistoriaDto> Handle(CrearHistoriaCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);
        await BacklogComun.ValidarEpicaAsync(_epicas, request.EpicaId, request.ProyectoId, cancellationToken);

        var orden = await _historias.SiguienteOrdenAsync(request.ProyectoId, cancellationToken);
        var historia = Historia.Crear(request.ProyectoId, request.Titulo, request.Descripcion, request.Prioridad, request.EpicaId, orden);

        await _historias.AgregarAsync(historia, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return historia.ADto();
    }
}
