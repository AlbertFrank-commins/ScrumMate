using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Proyectos;

/// <summary>Agrega un miembro por su correo (debe tener cuenta). Rol: Product Owner.</summary>
public sealed record AgregarMiembroCommand(Guid ProyectoId, string Email, RolProyecto Rol) : IRequest<MiembroDto>;

public sealed class AgregarMiembroValidator : AbstractValidator<AgregarMiembroCommand>
{
    public AgregarMiembroValidator()
    {
        RuleFor(x => x.ProyectoId).NotEmpty();
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("El correo no es válido.");
        RuleFor(x => x.Rol).IsInEnum().WithMessage("El rol no es válido.");
    }
}

public sealed class AgregarMiembroHandler : IRequestHandler<AgregarMiembroCommand, MiembroDto>
{
    private readonly IProyectoRepository _proyectos;
    private readonly IUsuarioRepository _usuarios;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public AgregarMiembroHandler(IProyectoRepository proyectos, IUsuarioRepository usuarios, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _proyectos = proyectos;
        _usuarios = usuarios;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<MiembroDto> Handle(AgregarMiembroCommand request, CancellationToken cancellationToken)
    {
        await _autorizacion.ExigirRolAsync(request.ProyectoId, [RolProyecto.ProductOwner], cancellationToken);

        var email = Usuario.NormalizarEmail(request.Email);
        var usuario = await _usuarios.ObtenerPorEmailAsync(email, cancellationToken)
            ?? throw new NoEncontradoException("Usuario con correo", email);

        var proyecto = await _proyectos.ObtenerConMiembrosAsync(request.ProyectoId, cancellationToken)
            ?? throw new NoEncontradoException("Proyecto", request.ProyectoId);

        proyecto.AgregarMiembro(usuario.Id, request.Rol);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return new MiembroDto(usuario.Id, usuario.Nombre, usuario.Email, request.Rol);
    }
}
