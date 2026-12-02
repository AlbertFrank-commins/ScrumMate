using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Auth;

/// <summary>Registra un usuario nuevo. Público.</summary>
public sealed record RegistrarUsuarioCommand(string Nombre, string Email, string Password) : IRequest<UsuarioDto>;

public sealed class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioCommand>
{
    public RegistrarUsuarioValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(Usuario.NombreMaximo);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("El correo no es válido.")
            .MaximumLength(Usuario.EmailMaximo);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
            .MaximumLength(72).WithMessage("La contraseña no puede superar 72 caracteres.")
            .Matches("[A-Za-z]").WithMessage("La contraseña debe tener al menos una letra.")
            .Matches("[0-9]").WithMessage("La contraseña debe tener al menos un número.");
    }
}

public sealed class RegistrarUsuarioHandler : IRequestHandler<RegistrarUsuarioCommand, UsuarioDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarUsuarioHandler(IUsuarioRepository usuarios, IPasswordHasher hasher, IUnitOfWork unitOfWork)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var email = Usuario.NormalizarEmail(request.Email);
        if (await _usuarios.ExisteEmailAsync(email, cancellationToken))
        {
            throw new ConflictoException("Ya existe una cuenta con ese correo.");
        }

        var usuario = Usuario.Crear(request.Nombre, email, _hasher.Hash(request.Password));
        await _usuarios.AgregarAsync(usuario, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return usuario.ADto();
    }
}
