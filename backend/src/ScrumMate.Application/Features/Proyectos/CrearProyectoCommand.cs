using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Crea un proyecto; el creador queda como Product Owner.</summary>
public sealed record CrearProyectoCommand(string Nombre, string? Descripcion) : IRequest<Guid>;

public sealed class CrearProyectoValidator : AbstractValidator<CrearProyectoCommand>
{
    public CrearProyectoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del proyecto es obligatorio.")
            .MaximumLength(Proyecto.NombreMaximo);
        RuleFor(x => x.Descripcion).MaximumLength(Proyecto.DescripcionMaxima);
    }
}

public sealed class CrearProyectoHandler : IRequestHandler<CrearProyectoCommand, Guid>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;

    public CrearProyectoHandler(IProyectoRepository proyectos, IUsuarioActual usuarioActual, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CrearProyectoCommand request, CancellationToken cancellationToken)
    {
        var proyecto = Proyecto.Crear(request.Nombre, request.Descripcion, _usuarioActual.Id);
        await _proyectos.AgregarAsync(proyecto, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return proyecto.Id;
    }
}
