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

    [Fact]
    public void QuitarMiembro_UnicoProductOwner_LanzaRN09()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);

        var accion = () => proyecto.QuitarMiembro(Albert);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.AlMenosUnPo);
    }

    [Fact]
    public void QuitarMiembro_ConOtroProductOwner_LoQuita()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);
        var eliana = Guid.NewGuid();
        proyecto.AgregarMiembro(eliana, RolProyecto.ProductOwner);

        proyecto.QuitarMiembro(Albert);

        proyecto.ObtenerRol(Albert).Should().BeNull();
        proyecto.Miembros.Should().ContainSingle();
    }

    [Fact]
    public void QuitarMiembro_Desarrollador_LoQuita()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);
        var ezequiel = Guid.NewGuid();
        proyecto.AgregarMiembro(ezequiel, RolProyecto.Desarrollador);

        proyecto.QuitarMiembro(ezequiel);

        proyecto.ObtenerRol(ezequiel).Should().BeNull();
    }

    [Fact]
    public void QuitarMiembro_NoMiembro_Lanza()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);

        var accion = () => proyecto.QuitarMiembro(Guid.NewGuid());

        accion.Should().Throw<ReglaNegocioException>();
    }

    [Fact]
    public void CambiarRolMiembro_UnicoProductOwnerADesarrollador_LanzaRN09()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);

        var accion = () => proyecto.CambiarRolMiembro(Albert, RolProyecto.Desarrollador);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.AlMenosUnPo);
        proyecto.ObtenerRol(Albert).Should().Be(RolProyecto.ProductOwner);
    }

    [Fact]
    public void CambiarRolMiembro_DesarrolladorAScrumMaster_CambiaElRol()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);
        var ezequiel = Guid.NewGuid();
        proyecto.AgregarMiembro(ezequiel, RolProyecto.Desarrollador);

        proyecto.CambiarRolMiembro(ezequiel, RolProyecto.ScrumMaster);

        proyecto.ObtenerRol(ezequiel).Should().Be(RolProyecto.ScrumMaster);
    }

    [Fact]
    public void CambiarRolMiembro_MismoRol_NoHaceNada()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, Albert);

        var accion = () => proyecto.CambiarRolMiembro(Albert, RolProyecto.ProductOwner);

        accion.Should().NotThrow();
    }
}
