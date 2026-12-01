using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Domain;

public class ProyectoTests
{
    private static readonly Guid Albert = Guid.NewGuid();

    [Fact]
    public void Crear_AgregaAlCreadorComoProductOwner()
    {
        var proyecto = Proyecto.Crear("  ScrumMate  ", "  Gestor ágil  ", Albert);

        proyecto.Nombre.Should().Be("ScrumMate");
        proyecto.Descripcion.Should().Be("Gestor ágil");
        proyecto.PropietarioId.Should().Be(Albert);
        proyecto.Miembros.Should().ContainSingle();
        proyecto.ObtenerRol(Albert).Should().Be(RolProyecto.ProductOwner);
    }

    [Fact]
    public void Crear_DescripcionVacia_QuedaNula()
    {
        Proyecto.Crear("ScrumMate", "   ", Albert).Descripcion.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_SinNombre_Lanza(string nombre)
    {
        var accion = () => Proyecto.Crear(nombre, null, Albert);

        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_NombreDemasiadoLargo_Lanza()
    {
        var accion = () => Proyecto.Crear(new string('x', Proyecto.NombreMaximo + 1), null, Albert);

        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AgregarMiembro_NuevoUsuario_LoAgregaConSuRol()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);
        var eliana = Guid.NewGuid();

        proyecto.AgregarMiembro(eliana, RolProyecto.Desarrollador);

        proyecto.Miembros.Should().HaveCount(2);
        proyecto.ObtenerRol(eliana).Should().Be(RolProyecto.Desarrollador);
    }

    [Fact]
    public void AgregarMiembro_Duplicado_Lanza()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);

        var accion = () => proyecto.AgregarMiembro(Albert, RolProyecto.ScrumMaster);

        accion.Should().Throw<ReglaNegocioException>();
    }

    [Fact]
    public void ObtenerRol_NoMiembro_DevuelveNull()
    {
        Proyecto.Crear("ScrumMate", null, Albert).ObtenerRol(Guid.NewGuid()).Should().BeNull();
    }

    [Fact(Skip = "Pendiente: RN-09 (commit 5)")]
    public void QuitarMiembro_UnicoProductOwner_LanzaRN09()
    {
    }
}
