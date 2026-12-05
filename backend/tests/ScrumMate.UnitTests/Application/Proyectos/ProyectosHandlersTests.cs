using Moq;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Proyectos;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.UnitTests.Application.Proyectos;

public class ProyectosHandlersTests
{
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IUsuarioActual> _usuarioActual = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Guid _albert = Guid.NewGuid();

    public ProyectosHandlersTests()
    {
        _usuarioActual.Setup(u => u.Id).Returns(_albert);
    }

    [Fact]
    public async Task Crear_GuardaElProyectoConElUsuarioComoProductOwner()
    {
        Proyecto? guardado = null;
        _proyectos.Setup(r => r.AgregarAsync(It.IsAny<Proyecto>(), It.IsAny<CancellationToken>()))
            .Callback<Proyecto, CancellationToken>((p, _) => guardado = p)
            .Returns(Task.CompletedTask);

        var id = await new CrearProyectoHandler(_proyectos.Object, _usuarioActual.Object, _unitOfWork.Object)
            .Handle(new CrearProyectoCommand("ScrumMate", null), CancellationToken.None);

        guardado.Should().NotBeNull();
        guardado!.Id.Should().Be(id);
        guardado.ObtenerRol(_albert).Should().Be(RolProyecto.ProductOwner);
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Actualizar_SinRolProductOwner_NoGuarda()
    {
        var proyectoId = Guid.NewGuid();
        _autorizacion
            .Setup(a => a.ExigirRolAsync(proyectoId, It.IsAny<IReadOnlyCollection<RolProyecto>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ProhibidoException("Esta acción requiere el rol Product Owner."));

        var accion = () => new ActualizarProyectoHandler(_proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ActualizarProyectoCommand(proyectoId, "Otro nombre", null), CancellationToken.None);

        await accion.Should().ThrowAsync<ProhibidoException>();
        _unitOfWork.Verify(u => u.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_ProductOwner_CambiaNombre()
    {
        var proyecto = Proyecto.Crear("ScrumMate", null, _albert);
        _proyectos.Setup(r => r.ObtenerPorIdAsync(proyecto.Id, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);

        await new ActualizarProyectoHandler(_proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new ActualizarProyectoCommand(proyecto.Id, "ScrumMate v2", "Nueva descripción"), CancellationToken.None);

        proyecto.Nombre.Should().Be("ScrumMate v2");
        proyecto.Descripcion.Should().Be("Nueva descripción");
        _autorizacion.Verify(a => a.ExigirRolAsync(proyecto.Id,
            It.Is<IReadOnlyCollection<RolProyecto>>(r => r.Contains(RolProyecto.ProductOwner)), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Listar_DevuelveElRolDelUsuarioEnCadaProyecto()
    {
        var propio = Proyecto.Crear("A", null, _albert);
        var ajeno = Proyecto.Crear("B", null, Guid.NewGuid());
        ajeno.AgregarMiembro(_albert, RolProyecto.ScrumMaster);
        _proyectos.Setup(r => r.ListarPorUsuarioAsync(_albert, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Proyecto> { propio, ajeno });

        var lista = await new ListarMisProyectosHandler(_proyectos.Object, _usuarioActual.Object)
            .Handle(new ListarMisProyectosQuery(), CancellationToken.None);

        lista.Should().HaveCount(2);
        lista.Single(p => p.Nombre == "A").MiRol.Should().Be(RolProyecto.ProductOwner);
        lista.Single(p => p.Nombre == "B").MiRol.Should().Be(RolProyecto.ScrumMaster);
        lista.Single(p => p.Nombre == "B").CantidadMiembros.Should().Be(2);
    }

    [Fact]
    public async Task Eliminar_ProyectoInexistente_LanzaNoEncontrado()
    {
        var accion = () => new EliminarProyectoHandler(_proyectos.Object, _autorizacion.Object, _unitOfWork.Object)
            .Handle(new EliminarProyectoCommand(Guid.NewGuid()), CancellationToken.None);

        await accion.Should().ThrowAsync<NoEncontradoException>();
    }
}
