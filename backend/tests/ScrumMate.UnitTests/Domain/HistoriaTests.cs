using ScrumMate.Domain.Common;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Domain;

public class HistoriaTests
{
    private static Historia Nueva() => Historia.Crear(Guid.NewGuid(), "Como PO quiero crear sprints", null, Prioridad.Alta, null, 1);

    [Fact]
    public void Crear_EmpiezaPorHacerSinPuntosNiSprint()
    {
        var historia = Historia.Crear(Guid.NewGuid(), "  Como PO quiero crear sprints  ", "  ", Prioridad.Alta, null, 3);

        historia.Titulo.Should().Be("Como PO quiero crear sprints");
        historia.Descripcion.Should().BeNull();
        historia.Estado.Should().Be(EstadoHistoria.PorHacer);
        historia.Puntos.Should().BeNull();
        historia.SprintId.Should().BeNull();
        historia.OrdenBacklog.Should().Be(3);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_SinTitulo_Lanza(string titulo)
    {
        var accion = () => Historia.Crear(Guid.NewGuid(), titulo, null, Prioridad.Media, null, 1);

        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Crear_PrioridadInvalida_Lanza()
    {
        var accion = () => Historia.Crear(Guid.NewGuid(), "Título", null, (Prioridad)99, null, 1);

        accion.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(20)]
    [InlineData(34)]
    public void Estimar_ConValorNoFibonacci_LanzaRN04(int puntos)
    {
        var historia = Nueva();

        var accion = () => historia.Estimar(puntos);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.PuntosFibonacci);
        historia.Puntos.Should().BeNull();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(13)]
    [InlineData(21)]
    public void Estimar_ConValorFibonacci_AsignaPuntos(int puntos)
    {
        var historia = Nueva();

        historia.Estimar(puntos);

        historia.Puntos.Should().Be(puntos);
    }

    [Fact]
    public void AgregarCriterio_LoAgregaSinCumplir()
    {
        var historia = Nueva();

        var criterio = historia.AgregarCriterio(" hay un sprint activo ", "creo otro", "veo un error");

        historia.Criterios.Should().ContainSingle();
        criterio.HistoriaId.Should().Be(historia.Id);
        criterio.Dado.Should().Be("hay un sprint activo");
        criterio.Cumplido.Should().BeFalse();
    }

    [Fact]
    public void AgregarCriterio_SinEntonces_Lanza()
    {
        var accion = () => Nueva().AgregarCriterio("dado", "cuando", " ");

        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CambiarOrden_MenorQueUno_Lanza()
    {
        var accion = () => Nueva().CambiarOrden(0);

        accion.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact(Skip = "Pendiente: RN-07 (commit 8)")]
    public void CambiarEstado_AHechoDesdePorHacer_LanzaRN07()
    {
    }

    [Fact(Skip = "Pendiente: RN-07 (commit 8)")]
    public void CambiarEstado_AHechoConCriteriosPendientes_LanzaRN07()
    {
    }

    [Fact(Skip = "Pendiente: historial (commit 8)")]
    public void CambiarEstado_RegistraHistorial()
    {
    }
}
