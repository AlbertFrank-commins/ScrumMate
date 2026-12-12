using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using ScrumMate.Application;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Auth;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.Features.Ia;
using ScrumMate.Application.IA;
using ScrumMate.Domain.Entities;

namespace ScrumMate.UnitTests.Application.Comun;

/// <summary>
/// MediatR tal como lo registra AddApplication: los validadores corren antes del handler,
/// también en el chat (streaming).
/// </summary>
public class PipelineTests
{
    private readonly Mock<IEpicaRepository> _epicas = new();
    private readonly Mock<IAutorizacionProyecto> _autorizacion = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IProyectoRepository> _proyectos = new();
    private readonly Mock<IAsistenteIaService> _asistente = new();
    private readonly Mock<IUsuarioActual> _usuarioActual = new();
    private readonly Mock<IUsuarioRepository> _usuarios = new();

    private IMediator Mediador()
    {
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AddApplication();
        servicios.AddSingleton(_epicas.Object);
        servicios.AddSingleton(_autorizacion.Object);
        servicios.AddSingleton(_unitOfWork.Object);
        servicios.AddSingleton(_proyectos.Object);
        servicios.AddSingleton(_asistente.Object);
        servicios.AddSingleton(_usuarioActual.Object);
        servicios.AddSingleton(_usuarios.Object);
        return servicios.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Fact]
    public async Task ComandoInvalido_NoLlegaAlHandler()
    {
        var accion = () => Mediador().Send(new CrearEpicaCommand(Guid.NewGuid(), "", null, "rojo"));

        var error = await accion.Should().ThrowAsync<ValidationException>();
        error.Which.Errors.Select(e => e.PropertyName).Should().BeEquivalentTo(["Titulo", "Color"]);
        _epicas.Verify(r => r.AgregarAsync(It.IsAny<Epica>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ComandoValido_LlegaAlHandler()
    {
        var proyectoId = Guid.NewGuid();

        var epica = await Mediador().Send(new CrearEpicaCommand(proyectoId, "Pagos", null, "#123456"));

        epica.Titulo.Should().Be("Pagos");
        _epicas.Verify(r => r.AgregarAsync(It.IsAny<Epica>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConsultaSinValidadores_PasaDirecto()
    {
        var usuario = Usuario.Crear("Ana", "ana@correo.com", "hash");
        _usuarioActual.Setup(u => u.Id).Returns(usuario.Id);
        _usuarios.Setup(r => r.ObtenerPorIdAsync(usuario.Id, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);

        var dto = await Mediador().Send(new ObtenerUsuarioActualQuery());

        dto.Email.Should().Be("ana@correo.com");
    }

    [Fact]
    public async Task ChatInvalido_FallaAntesDeLlamarAlModelo()
    {
        var accion = async () =>
        {
            await foreach (var _ in Mediador().CreateStream(new ChatProyectoCommand(Guid.NewGuid(), "")))
            {
            }
        };

        await accion.Should().ThrowAsync<ValidationException>();
        _asistente.Verify(a => a.ChatAsync(It.IsAny<Proyecto>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChatValido_DevuelveLosFragmentosEnOrden()
    {
        var proyecto = Proyecto.Crear("Demo", null, Guid.NewGuid());
        _proyectos.Setup(r => r.ObtenerPorIdAsync(proyecto.Id, It.IsAny<CancellationToken>())).ReturnsAsync(proyecto);
        _asistente.Setup(a => a.ChatAsync(proyecto, "¿Cómo vamos?", It.IsAny<CancellationToken>())).Returns(Fragmentos("Va ", "bien."));

        var recibidos = new List<string>();
        await foreach (var fragmento in Mediador().CreateStream(new ChatProyectoCommand(proyecto.Id, "¿Cómo vamos?")))
        {
            recibidos.Add(fragmento);
        }

        recibidos.Should().Equal("Va ", "bien.");
        _autorizacion.Verify(a => a.ExigirMiembroAsync(proyecto.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static async IAsyncEnumerable<string> Fragmentos(params string[] fragmentos)
    {
        foreach (var f in fragmentos)
        {
            await Task.Yield();
            yield return f;
        }
    }
}
