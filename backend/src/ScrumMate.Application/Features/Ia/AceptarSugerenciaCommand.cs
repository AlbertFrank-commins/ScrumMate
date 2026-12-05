using FluentValidation;
using MediatR;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.Features.Backlog;
using ScrumMate.Application.IA;
using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.Features.Ia;

/// <summary>
/// RN-10: convierte una sugerencia en datos reales. Historias → crea historias (PO); Criterios → los agrega (PO);
/// Estimacion → estima la historia (miembro). <c>SalidaEditadaJson</c> lleva la versión que el usuario revisó
/// (por ejemplo, solo algunas historias o un texto corregido); se valida igual que la respuesta del modelo.
/// </summary>
public sealed record AceptarSugerenciaCommand(Guid SugerenciaId, string? SalidaEditadaJson) : IRequest<SugerenciaAceptadaDto>;

/// <summary>Validaciones de entrada (formato, longitudes, requeridos). Las reglas de negocio van en el dominio.</summary>
public sealed class AceptarSugerenciaValidator : AbstractValidator<AceptarSugerenciaCommand>
{
    public AceptarSugerenciaValidator()
    {
        RuleFor(x => x.SugerenciaId).NotEmpty();
        RuleFor(x => x.SalidaEditadaJson).MaximumLength(50_000);
    }
}

public sealed class AceptarSugerenciaHandler : IRequestHandler<AceptarSugerenciaCommand, SugerenciaAceptadaDto>
{
    private readonly ISugerenciaIaRepository _sugerencias;
    private readonly IHistoriaRepository _historias;
    private readonly LlmRespuestaValidator _validador;
    private readonly IAutorizacionProyecto _autorizacion;
    private readonly IUnitOfWork _unitOfWork;

    public AceptarSugerenciaHandler(ISugerenciaIaRepository sugerencias, IHistoriaRepository historias, LlmRespuestaValidator validador, IAutorizacionProyecto autorizacion, IUnitOfWork unitOfWork)
    {
        _sugerencias = sugerencias;
        _historias = historias;
        _validador = validador;
        _autorizacion = autorizacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<SugerenciaAceptadaDto> Handle(AceptarSugerenciaCommand request, CancellationToken cancellationToken)
    {
        var sugerencia = await _sugerencias.ObtenerPorIdAsync(request.SugerenciaId, cancellationToken)
            ?? throw new NoEncontradoException("Sugerencia", request.SugerenciaId);

        if (sugerencia.Tipo == TipoSugerencia.Estimacion)
        {
            await _autorizacion.ExigirMiembroAsync(sugerencia.ProyectoId, cancellationToken);
        }
        else
        {
            await _autorizacion.ExigirRolAsync(sugerencia.ProyectoId, BacklogComun.SoloProductOwner, cancellationToken);
        }

        // Antes de crear nada: si ya se aceptó o rechazó, o es solo informativa, no se toca el backlog.
        sugerencia.ExigirAceptable();

        var editada = string.IsNullOrWhiteSpace(request.SalidaEditadaJson) ? null : request.SalidaEditadaJson;
        var json = editada ?? sugerencia.SalidaJson;

        SugerenciaAceptadaDto resultado;
        string salidaFinal;
        switch (sugerencia.Tipo)
        {
            case TipoSugerencia.Historias:
                var historias = Leer<RespuestaHistorias>(json, RespuestasIa.Normalizar);
                resultado = new SugerenciaAceptadaDto(sugerencia.Id, sugerencia.Tipo, await CrearHistoriasAsync(sugerencia.ProyectoId, historias, cancellationToken), null);
                salidaFinal = RespuestasIa.Serializar(historias);
                break;

            case TipoSugerencia.Criterios:
                var criterios = Leer<RespuestaCriterios>(json, RespuestasIa.Normalizar);
                var historia = await HistoriaObjetivoAsync(sugerencia, cancellationToken);
                var ids = criterios.Criterios.Select(c => historia.AgregarCriterio(c.Dado, c.Cuando, c.Entonces).Id).ToList();
                resultado = new SugerenciaAceptadaDto(sugerencia.Id, sugerencia.Tipo, ids, null);
                salidaFinal = RespuestasIa.Serializar(criterios);
                break;

            case TipoSugerencia.Estimacion:
                var estimacion = Leer<RespuestaEstimacion>(json, RespuestasIa.Normalizar);
                var estimada = await HistoriaObjetivoAsync(sugerencia, cancellationToken);
                estimada.Estimar(estimacion.Puntos);
                resultado = new SugerenciaAceptadaDto(sugerencia.Id, sugerencia.Tipo, [estimada.Id], estimacion.Puntos);
                salidaFinal = RespuestasIa.Serializar(estimacion);
                break;

            default:
                throw new InvalidOperationException($"Tipo de sugerencia no aceptable: {sugerencia.Tipo}.");
        }

        sugerencia.Aceptar(editada is null ? null : salidaFinal);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
        return resultado;
    }

    private delegate string? Normalizador<T>(ref T valor);

    /// <summary>La versión editada pasa las mismas reglas que la respuesta del modelo; si no, 400.</summary>
    private T Leer<T>(string json, Normalizador<T> normalizar) where T : class
    {
        if (!_validador.IntentarValidar<T>(json, out var valor, out var error) || (error = normalizar(ref valor!)) is not null)
        {
            throw new ValidationException([new FluentValidation.Results.ValidationFailure(nameof(AceptarSugerenciaCommand.SalidaEditadaJson), error)]);
        }

        return valor;
    }

    private async Task<IReadOnlyList<Guid>> CrearHistoriasAsync(Guid proyectoId, RespuestaHistorias respuesta, CancellationToken ct)
    {
        var orden = await _historias.SiguienteOrdenAsync(proyectoId, ct);
        var ids = new List<Guid>();

        foreach (var sugerida in respuesta.Historias)
        {
            var historia = Historia.Crear(proyectoId, sugerida.Titulo, RespuestasIa.Descripcion(sugerida), sugerida.Prioridad, null, orden++);
            await _historias.AgregarAsync(historia, ct);
            ids.Add(historia.Id);
        }

        return ids;
    }

    private async Task<Historia> HistoriaObjetivoAsync(SugerenciaIa sugerencia, CancellationToken ct)
    {
        var historiaId = sugerencia.ObjetivoId ?? throw new NoEncontradoException("Historia", Guid.Empty);
        var historia = await BacklogComun.ObtenerHistoriaAsync(_historias, historiaId, conCriterios: true, ct);
        return historia.ProyectoId == sugerencia.ProyectoId ? historia : throw new NoEncontradoException("Historia", historiaId);
    }
}
