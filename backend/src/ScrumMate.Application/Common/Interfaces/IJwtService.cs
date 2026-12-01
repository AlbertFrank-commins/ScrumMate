using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.Common.Interfaces;

public interface IJwtService
{
    TokenGenerado GenerarToken(Usuario usuario);
}

public sealed record TokenGenerado(string Valor, DateTime ExpiraEn);
