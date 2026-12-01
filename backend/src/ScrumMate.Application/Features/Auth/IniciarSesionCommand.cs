using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Features.Auth;

/// <summary>Inicia sesión y devuelve el JWT. Público.</summary>
public sealed record IniciarSesionCommand(string Email, string Password) : IRequest<SesionDto>;

public sealed class IniciarSesionValidator : AbstractValidator<IniciarSesionCommand>
{
    public IniciarSesionValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("El correo es obligatorio.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}

public sealed class IniciarSesionHandler : IRequestHandler<IniciarSesionCommand, SesionDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;

    public IniciarSesionHandler(IUsuarioRepository usuarios, IPasswordHasher hasher, IJwtService jwt)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<SesionDto> Handle(IniciarSesionCommand request, CancellationToken cancellationToken)
    {
        Usuario? usuario;
        try
        {
            usuario = await _usuarios.ObtenerPorEmailAsync(Usuario.NormalizarEmail(request.Email), cancellationToken);
        }
        catch (ArgumentException)
        {
            throw new CredencialesInvalidasException();
        }

        // Mismo error si no existe o si la contraseña falla: no revelamos qué correos están registrados.
        if (usuario is null || !_hasher.Verificar(request.Password, usuario.PasswordHash))
        {
            throw new CredencialesInvalidasException();
        }

        var token = _jwt.GenerarToken(usuario);
        return new SesionDto(token.Valor, token.ExpiraEn, usuario.ADto());
    }
}
