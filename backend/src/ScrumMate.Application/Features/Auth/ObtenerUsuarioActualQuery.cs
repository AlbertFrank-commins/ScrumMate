using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Application.Features.Auth;

/// <summary>Devuelve el usuario autenticado.</summary>
public sealed record ObtenerUsuarioActualQuery() : IRequest<UsuarioDto>;

public sealed class ObtenerUsuarioActualHandler : IRequestHandler<ObtenerUsuarioActualQuery, UsuarioDto>
{
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUsuarioRepository _usuarios;

    public ObtenerUsuarioActualHandler(IUsuarioActual usuarioActual, IUsuarioRepository usuarios)
    {
        _usuarioActual = usuarioActual;
        _usuarios = usuarios;
    }

    public async Task<UsuarioDto> Handle(ObtenerUsuarioActualQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarios.ObtenerPorIdAsync(_usuarioActual.Id, cancellationToken)
            ?? throw new NoEncontradoException("Usuario", _usuarioActual.Id);

        return usuario.ADto();
    }
}
