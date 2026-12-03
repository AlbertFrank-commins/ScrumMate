using Moq;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Reportes;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Reportes;

public class ReportesHandlersTests
{
    private readonly Mock<ISprintRepository> _sprints = new();
    private readonly Mock<IHistoriaRepository> _historias = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Guid _proyectoId = Guid.NewGuid();

    private Sprint SprintCerrado(string nombre, int hechos, int pendientes)
    {
        var sprint = Sprint.Crear(_proyectoId, nombre, null, new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 15));
        var hecha = Historia.Crear(_proyectoId, "Hecha", null, Prioridad.Media, null, 1);
        var pendiente = Historia.Crear(_proyectoId, "Pendiente", null, Prioridad.Media, null, 2);
        hecha.Estimar(hechos);
        pendiente.Estimar(pendientes);
        sprint.AgregarHistoria(hecha);
        sprint.AgregarHistoria(pendiente);
        sprint.Iniciar(false);
        hecha.CambiarEstado(EstadoHistoria.EnRevision, Guid.NewGuid());
        hecha.CambiarEstado(EstadoHistoria.Hecho, Guid.NewGuid());
        sprint.Cerrar();
        return sprint;
    }

    [Fact]
    public async Task Velocidad_SoloSprintsCerradosConLoComprometidoAlCierre()
    {
        var cerrado = SprintCerrado("Sprint 1", hechos: 5, pendientes: 3);
        var activo = Sprint.Crear(_proyectoId, "Sprint 2", null, new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 29));
        activo.Iniciar(false);
        _sprints.Setup(r => r.ListarPorProyectoAsync(_proyectoId, It.IsAny<CancellationToken>())).ReturnsAsync([cerrado, activo]);

        var velocidad = await new ObtenerVelocidadHandler(_sprints.Object, _autorizacion.Object)
            .Handle(new ObtenerVelocidadQuery(_proyectoId), CancellationToken.None);

        velocidad.Should().ContainSingle().Which.Should().Be(new VelocidadDto(cerrado.Id, "Sprint 1", 8, 5));
        _autorizacion.Verify(a => a.ExigirMiembroAsync(_proyectoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResumenEstados_RellenaConCeroLosEstadosSinHistorias()
    {
        _historias.Setup(r => r.ContarPorEstadoAsync(_proyectoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<EstadoHistoria, int> { [EstadoHistoria.PorHacer] = 4, [EstadoHistoria.Hecho] = 2 });

        var resumen = await new ObtenerResumenEstadosHandler(_historias.Object, _autorizacion.Object)
            .Handle(new ObtenerResumenEstadosQuery(_proyectoId), CancellationToken.None);

        resumen.Should().Be(new ResumenEstadosDto(4, 0, 0, 2));
        resumen.Total.Should().Be(6);
    }
}
