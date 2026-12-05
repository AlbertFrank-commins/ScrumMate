using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Backlog;

/// <summary>Edita título, descripción, prioridad y épica. Rol: Product Owner (RN-02).</summary>
public sealed record ActualizarHistoriaCommand(Guid HistoriaId, string Titulo, string? Descripcion, Prioridad Prioridad, Guid? EpicaId) : IRequest<HistoriaDto>;

public sealed class ActualizarHistoriaValidator : AbstractValidator<ActualizarHistoriaCommand>
{
    public ActualizarHistoriaValidator()
    {
        RuleFor(x => x.HistoriaId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("El título de la historia es obligatorio.").MaximumLength(Historia.TituloMaximo);
        RuleFor(x => x.Descripcion).MaximumLength(Historia.DescripcionMaxima);
        RuleFor(x => x.Prioridad).IsInEnum().WithMessage("La prioridad no es válida.");
    }
}

public sealed class ActualizarHistoriaHandler : IRequestHandler<ActualizarHistoriaCommand, HistoriaDto>
{
    private readonly IHistoriaRepository _historias;
    private readonly IEpicaRepository _epicas;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarHistoriaHandler(IHistoriaRepository historias, IEpicaRepository epicas, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _historias = historias;
        _epicas = epicas;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<HistoriaDto> Handle(ActualizarHistoriaCommand request, CancellationToken cancellationToken)
    {
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, request.HistoriaId, conCriterios: false, cancellationToken);
        await _autorizacion.ExigirRolAsync(historia.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);
        await BacklogComun.ValidarEpicaAsync(_epicas, request.EpicaId, historia.ProyectoId, cancellationToken);

        historia.Actualizar(request.Titulo, request.Descripcion, request.Prioridad, request.EpicaId);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return historia.ADto();
    }
}
