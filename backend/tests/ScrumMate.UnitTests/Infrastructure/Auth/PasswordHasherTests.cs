using ScrumMate.Infrastructure.Auth;

namespace ScrumMate.UnitTests.Infrastructure.Auth;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_NoGuardaLaContrasenaEnTextoPlano_YSeVerifica()
    {
        var hash = _hasher.Hash("Secreta123");

        hash.Should().NotContain("Secreta123");
        _hasher.Verificar("Secreta123", hash).Should().BeTrue();
        _hasher.Verificar("Otra123", hash).Should().BeFalse();
    }

    [Fact]
    public void Verificar_HashMalFormado_DevuelveFalse()
    {
        _hasher.Verificar("Secreta123", "no-es-bcrypt").Should().BeFalse();
    }
}
