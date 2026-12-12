using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Extensions.Logging;
using ScrumMate.Application.Common.Exceptions;
using ScrumMate.Application.Common.Interfaces;
using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Entities;
using ScrumMate.Domain.Enums;

namespace ScrumMate.Application.IA;

/// <summary>
/// Arma el contexto, rellena la plantilla, llama al modelo, valida el JSON (con un reintento)
/// y guarda la respuesta como SugerenciaIa pendiente. RN-10: aquí nunca se crean historias ni criterios.
/// </summary>
public sealed class AsistenteIaService : IAsistenteIaService
{
    private const int MaximoHistoriasEnContexto = 40;

    private readonly ILlmProvider _llm;
    private readonly IPromptRepository _prompts;
    private readonly LlmRespuestaValidator _validador;
    private readonly ISugerenciaIaRepository _sugerencias;
    private readonly IHistoriaRepository _historias;
    private readonly ISprintRepository _sprints;
    private readonly IHistorialEstadoRepository _historial;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _reloj;
    private readonly ILogger<AsistenteIaService> _logger;

    public AsistenteIaService(
        ILlmProvider llm,
        IPromptRepository prompts,
        LlmRespuestaValidator validador,
        ISugerenciaIaRepository sugerencias,
        IHistoriaRepository historias,
        ISprintRepository sprints,
        IHistorialEstadoRepository historial,
        IUsuarioActual usuarioActual,
        IUnitOfWork unitOfWork,
        TimeProvider reloj,
        ILogger<AsistenteIaService> logger)
    {
        _llm = llm;
        _prompts = prompts;
        _validador = validador;
        _sugerencias = sugerencias;
        _historias = historias;
        _sprints = sprints;
        _historial = historial;
        _usuarioActual = usuarioActual;
        _unitOfWork = unitOfWork;
        _reloj = reloj;
        _logger = logger;
    }

    public async Task<SugerenciaHistoriasDto> GenerarHistoriasAsync(Proyecto proyecto, string idea, CancellationToken ct = default)
    {
        var prompt = _prompts.Renderizar("generar-historias.v1", new Dictionary<string, string>
        {
            ["proyecto"] = DescribirProyecto(proyecto),
            ["idea"] = idea.Trim(),
        });

        var (respuesta, duracion) = await GenerarJsonAsync<RespuestaHistorias>(prompt, RespuestasIa.Normalizar, ct);
        var sugerencia = await GuardarAsync(proyecto.Id, TipoSugerencia.Historias, null, idea, respuesta, duracion, ct);
        return new SugerenciaHistoriasDto(sugerencia.Id, respuesta.Historias);
    }

    public async Task<SugerenciaCriteriosDto> GenerarCriteriosAsync(Historia historia, CancellationToken ct = default)
    {
        var prompt = _prompts.Renderizar("generar-criterios.v1", new Dictionary<string, string>
        {
            ["historia"] = DescribirHistoria(historia),
        });

        var (respuesta, duracion) = await GenerarJsonAsync<RespuestaCriterios>(prompt, RespuestasIa.Normalizar, ct);
        var sugerencia = await GuardarAsync(historia.ProyectoId, TipoSugerencia.Criterios, historia.Id, historia.Titulo, respuesta, duracion, ct);
        return new SugerenciaCriteriosDto(sugerencia.Id, respuesta.Criterios);
    }

    public async Task<EstimacionSugeridaDto> SugerirEstimacionAsync(Historia historia, CancellationToken ct = default)
    {
        var criterios = historia.Criterios.Count == 0
            ? "(sin criterios todavía)"
            : string.Join("\n", historia.Criterios.Select(c => $"- Dado {c.Dado}, cuando {c.Cuando}, entonces {c.Entonces}"));

        var prompt = _prompts.Renderizar("estimar.v2", new Dictionary<string, string>
        {
            ["historia"] = DescribirHistoria(historia),
            ["criterios"] = criterios,
        });

        var (respuesta, duracion) = await GenerarJsonAsync<RespuestaEstimacion>(prompt, RespuestasIa.Normalizar, ct);
        var sugerencia = await GuardarAsync(historia.ProyectoId, TipoSugerencia.Estimacion, historia.Id, historia.Titulo, respuesta, duracion, ct);
        return new EstimacionSugeridaDto(sugerencia.Id, respuesta.Puntos, respuesta.Justificacion ?? RespuestasIa.JustificacionPorDefecto);
    }

    public async Task<ResumenSprintDto> ResumirSprintAsync(Sprint sprint, CancellationToken ct = default)
    {
        var historias = await _historias.ListarPorSprintAsync(sprint.Id, ct);
        var historial = await _historial.ListarPorSprintAsync(sprint.Id, ct);
        var hoy = _reloj.GetUtcNow().UtcDateTime;

        var lineas = historias.Count == 0
            ? "(el sprint no tiene historias)"
            : string.Join("\n", historias.OrderBy(h => h.OrdenBacklog).Select(h =>
            {
                var ultimoCambio = historial.Where(c => c.HistoriaId == h.Id).Select(c => (DateTime?)c.Fecha).Max()
                    ?? sprint.FechaInicio.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                var dias = Math.Max((int)(hoy - ultimoCambio).TotalDays, 0);
                return $"- {h.Titulo} | {h.Estado} | {h.Puntos?.ToString() ?? "sin puntos"} pts | {dias} días";
            }));

        var prompt = _prompts.Renderizar("resumir-sprint.v1", new Dictionary<string, string>
        {
            ["meta"] = sprint.Meta ?? "(sin meta)",
            ["fechas"] = $"del {sprint.FechaInicio:yyyy-MM-dd} al {sprint.FechaFin:yyyy-MM-dd} (hoy {hoy:yyyy-MM-dd}, estado {sprint.Estado})",
            ["historias"] = lineas,
        });

        var (respuesta, duracion) = await GenerarJsonAsync<RespuestaResumen>(prompt, RespuestasIa.Normalizar, ct);
        var sugerencia = await GuardarAsync(sprint.ProyectoId, TipoSugerencia.ResumenSprint, sprint.Id, sprint.Nombre, respuesta, duracion, ct);
        return new ResumenSprintDto(sugerencia.Id, respuesta.Avance, respuesta.Bloqueos, respuesta.Riesgos, respuesta.Recomendacion);
    }

    public async IAsyncEnumerable<string> ChatAsync(Proyecto proyecto, string pregunta, [EnumeratorCancellation] CancellationToken ct = default)
    {
        var prompt = _prompts.Renderizar("chat-proyecto.v1", new Dictionary<string, string>
        {
            ["contexto"] = await ContextoChatAsync(proyecto, ct),
            ["pregunta"] = pregunta.Trim(),
        });

        var peticion = new LlmPeticion([LlmMensaje.Usuario(prompt)], FormatoJson: false);
        var reloj = Stopwatch.StartNew();
        var respuesta = new StringBuilder();

        await foreach (var fragmento in _llm.GenerarStreamAsync(peticion, ct))
        {
            respuesta.Append(fragmento);
            yield return fragmento;
        }

        // Se guarda para auditoría al terminar; el chat no se "acepta".
        var salida = RespuestasIa.Serializar(new { respuesta = respuesta.ToString() });
        await _sugerencias.AgregarAsync(SugerenciaIa.Crear(proyecto.Id, _usuarioActual.Id, TipoSugerencia.Chat, null,
            pregunta, salida, _llm.Modelo, (int)reloj.ElapsedMilliseconds), CancellationToken.None);
        await _unitOfWork.GuardarCambiosAsync(CancellationToken.None);
    }

    private delegate string? Normalizador<T>(ref T valor);

    /// <summary>
    /// Pide JSON al modelo y lo valida. Si no sirve, reintenta una vez explicándole el error.
    /// Si tampoco sirve, lanza RespuestaIaInvalidaException (502).
    /// </summary>
    private async Task<(T Respuesta, int DuracionMs)> GenerarJsonAsync<T>(string prompt, Normalizador<T> normalizar, CancellationToken ct)
        where T : class
    {
        var mensajes = new List<LlmMensaje> { LlmMensaje.Usuario(prompt) };
        var reloj = Stopwatch.StartNew();
        string? error = null;

        for (var intento = 1; intento <= 2; intento++)
        {
            var texto = await _llm.GenerarAsync(new LlmPeticion(mensajes), ct);

            if (_validador.IntentarValidar<T>(texto, out var resultado, out error))
            {
                error = normalizar(ref resultado!);
                if (error is null)
                {
                    return (resultado, (int)reloj.ElapsedMilliseconds);
                }
            }

            _logger.LogWarning("Respuesta inválida del modelo (intento {Intento}) para {Tipo}: {Error}", intento, typeof(T).Name, error);
            mensajes.Add(LlmMensaje.Asistente(texto));
            mensajes.Add(LlmMensaje.Usuario(
                $"Tu respuesta no es válida: {error} Corrígela y responde SOLO con el JSON en el formato pedido, sin texto adicional."));
        }

        throw new RespuestaIaInvalidaException(error ?? "La respuesta del modelo no es válida.");
    }

    private async Task<SugerenciaIa> GuardarAsync<T>(Guid proyectoId, TipoSugerencia tipo, Guid? objetivoId, string entrada, T salida, int duracionMs, CancellationToken ct)
    {
        var sugerencia = SugerenciaIa.Crear(proyectoId, _usuarioActual.Id, tipo, objetivoId, entrada,
            RespuestasIa.Serializar(salida), _llm.Modelo, duracionMs);

        await _sugerencias.AgregarAsync(sugerencia, ct);
        await _unitOfWork.GuardarCambiosAsync(ct);
        return sugerencia;
    }

    private static string DescribirProyecto(Proyecto proyecto) =>
        string.IsNullOrWhiteSpace(proyecto.Descripcion) ? proyecto.Nombre : $"{proyecto.Nombre} ({proyecto.Descripcion})";

    private static string DescribirHistoria(Historia historia) =>
        string.IsNullOrWhiteSpace(historia.Descripcion)
            ? $"Título: {historia.Titulo}"
            : $"Título: {historia.Titulo}\nDescripción: {historia.Descripcion}";

    /// <summary>Datos reales del proyecto que el chat puede usar: sprint activo, conteo por estado e historias.</summary>
    private async Task<string> ContextoChatAsync(Proyecto proyecto, CancellationToken ct)
    {
        var texto = new StringBuilder();
        texto.AppendLine($"Proyecto: {DescribirProyecto(proyecto)}");

        var activo = await _sprints.ObtenerActivoAsync(proyecto.Id, ct);
        if (activo is null)
        {
            texto.AppendLine("Sprint activo: ninguno.");
        }
        else
        {
            var enSprint = await _historias.ListarPorSprintAsync(activo.Id, ct);
            texto.AppendLine($"Sprint activo: {activo.Nombre}, del {activo.FechaInicio:yyyy-MM-dd} al {activo.FechaFin:yyyy-MM-dd}. Meta: {activo.Meta ?? "(sin meta)"}.");
            var comprometidos = enSprint.Sum(h => h.Puntos ?? 0);
            var terminados = enSprint.Where(h => h.Estado == EstadoHistoria.Hecho).Sum(h => h.Puntos ?? 0);
            texto.AppendLine($"Puntos del sprint: {comprometidos} comprometidos, {terminados} terminados.");

            // El porcentaje va calculado para que el modelo no tenga que hacer la cuenta (observación A-02).
            if (comprometidos > 0)
            {
                texto.AppendLine($"Avance del sprint: {Math.Round(100m * terminados / comprometidos, MidpointRounding.AwayFromZero)} % de los puntos terminados.");
            }
        }

        var conteo = await _historias.ContarPorEstadoAsync(proyecto.Id, ct);
        texto.AppendLine("Historias por estado: " + string.Join(", ",
            Enum.GetValues<EstadoHistoria>().Select(e => $"{e} {conteo.GetValueOrDefault(e)}")) + ".");

        var backlog = await _historias.ListarBacklogAsync(proyecto.Id, ct);
        texto.AppendLine($"Historias (máximo {MaximoHistoriasEnContexto}): título | estado | puntos | en sprint");
        foreach (var h in backlog.OrderBy(h => h.OrdenBacklog).Take(MaximoHistoriasEnContexto))
        {
            texto.AppendLine($"- {h.Titulo} | {h.Estado} | {h.Puntos?.ToString() ?? "sin puntos"} | {(h.SprintId is null ? "no" : "sí")}");
        }

        return texto.ToString().TrimEnd();
    }
}
