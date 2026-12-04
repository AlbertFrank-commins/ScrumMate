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

    private static readonly Guid Usuario = Guid.NewGuid();

    private static Historia EnSprint(int puntos = 3)
    {
        var historia = Nueva();
        historia.Estimar(puntos);
        historia.MoverASprint(Guid.NewGuid());
        return historia;
    }

    [Fact]
    public void MoverASprint_SinPuntos_LanzaRN05()
    {
        var accion = () => Nueva().MoverASprint(Guid.NewGuid());

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.HistoriaSinPuntosNoEntra);
    }

    [Fact]
    public void CambiarEstado_EnElBacklog_Lanza()
    {
        var accion = () => Nueva().CambiarEstado(EstadoHistoria.EnProgreso, Usuario);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("HISTORIA-SIN-SPRINT");
    }

    [Fact]
    public void CambiarEstado_AHechoDesdePorHacer_LanzaRN07()
    {
        var historia = EnSprint();

        var accion = () => historia.CambiarEstado(EstadoHistoria.Hecho, Usuario);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.HechoDesdeRevisionConCriterios);
        historia.Estado.Should().Be(EstadoHistoria.PorHacer);
        historia.Historial.Should().BeEmpty();
    }

    [Fact]
    public void CambiarEstado_AHechoConCriteriosPendientes_LanzaRN07()
    {
        var historia = EnSprint();
        historia.AgregarCriterio("dado", "cuando", "entonces");
        historia.CambiarEstado(EstadoHistoria.EnRevision, Usuario);

        var accion = () => historia.CambiarEstado(EstadoHistoria.Hecho, Usuario);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.HechoDesdeRevisionConCriterios);
        historia.Estado.Should().Be(EstadoHistoria.EnRevision);
    }

    [Fact]
    public void CambiarEstado_AHechoConCriteriosCumplidos_Funciona()
    {
        var historia = EnSprint();
        var criterio = historia.AgregarCriterio("dado", "cuando", "entonces");
        historia.CambiarEstado(EstadoHistoria.EnRevision, Usuario);
        historia.MarcarCriterio(criterio.Id, true);

        historia.CambiarEstado(EstadoHistoria.Hecho, Usuario);

        historia.Estado.Should().Be(EstadoHistoria.Hecho);
    }

    [Fact]
    public void CambiarEstado_RegistraHistorial()
    {
        var historia = EnSprint();

        historia.CambiarEstado(EstadoHistoria.EnProgreso, Usuario);
        historia.CambiarEstado(EstadoHistoria.EnRevision, Usuario);

        historia.Historial.Should().HaveCount(2);
        var ultimo = historia.Historial.Last();
        ultimo.HistoriaId.Should().Be(historia.Id);
        ultimo.EstadoAnterior.Should().Be(EstadoHistoria.EnProgreso);
        ultimo.EstadoNuevo.Should().Be(EstadoHistoria.EnRevision);
        ultimo.UsuarioId.Should().Be(Usuario);
        ultimo.Fecha.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void CambiarEstado_MismoEstado_NoRegistraNada()
    {
        var historia = EnSprint();

        historia.CambiarEstado(EstadoHistoria.PorHacer, Usuario);

        historia.Historial.Should().BeEmpty();
    }

    [Fact]
    public void CambiarEstado_ReabrirDesdeHecho_EstaPermitido()
    {
        var historia = EnSprint();
        historia.CambiarEstado(EstadoHistoria.EnRevision, Usuario);
        historia.CambiarEstado(EstadoHistoria.Hecho, Usuario);

        historia.CambiarEstado(EstadoHistoria.EnProgreso, Usuario);

        historia.Estado.Should().Be(EstadoHistoria.EnProgreso);
        historia.Historial.Should().HaveCount(3);
    }

    [Fact]
    public void MarcarCriterio_DesmarcarEnHecho_LanzaRN07()
    {
        var historia = EnSprint();
        var criterio = historia.AgregarCriterio("dado", "cuando", "entonces");
        historia.MarcarCriterio(criterio.Id, true);
        historia.CambiarEstado(EstadoHistoria.EnRevision, Usuario);
        historia.CambiarEstado(EstadoHistoria.Hecho, Usuario);

        var accion = () => historia.MarcarCriterio(criterio.Id, false);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be(ReglasNegocio.HechoDesdeRevisionConCriterios);
        criterio.Cumplido.Should().BeTrue();
    }

    [Fact]
    public void MarcarCriterio_DeOtraHistoria_Lanza()
    {
        var accion = () => EnSprint().MarcarCriterio(Guid.NewGuid(), true);

        accion.Should().Throw<ReglaNegocioException>().Which.Codigo.Should().Be("CRITERIO-NO-EXISTE");
    }

    [Fact]
    public void AsignarA_AsignaYQuita()
    {
        var historia = Nueva();

        historia.AsignarA(Usuario);
        historia.AsignadoAId.Should().Be(Usuario);

        historia.AsignarA(null);
        historia.AsignadoAId.Should().BeNull();
    }
}
