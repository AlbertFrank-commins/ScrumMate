using ScrumMate.Application.Common.Interfaces;

namespace ScrumMate.Infrastructure.Auth;

/// <summary>BCrypt con factor de trabajo 11 (≈ 150 ms por hash).</summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const int FactorTrabajo = 11;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, FactorTrabajo);

    public bool Verificar(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}
