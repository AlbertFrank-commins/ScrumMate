using ScrumMate.Application.IA.Modelos;
using ScrumMate.Domain.Entities;

namespace ScrumMate.Application.IA;

/// <summary>
/// Orquesta contexto + prompt + LLM + validación + registro de SugerenciaIa.
/// Recibe las entidades ya cargadas y autorizadas por los handlers. No crea historias ni criterios (RN-10).
/// </summary>
public interface IAsistenteIaService
{
    Task<SugerenciaHistoriasDto> GenerarHistoriasAsync(Proyecto proyecto, string idea, CancellationToken ct = default);
    Task<SugerenciaCriteriosDto> GenerarCriteriosAsync(Historia historia, CancellationToken ct = default);
    Task<EstimacionSugeridaDto> SugerirEstimacionAsync(Historia historia, CancellationToken ct = default);
    Task<ResumenSprintDto> ResumirSprintAsync(Sprint sprint, CancellationToken ct = default);
    IAsyncEnumerable<string> ChatAsync(Proyecto proyecto, string pregunta, CancellationToken ct = default);
}
