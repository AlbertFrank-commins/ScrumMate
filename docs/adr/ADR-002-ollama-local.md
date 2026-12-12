# ADR-002: IA local con Ollama y el modelo qwen2.5:3b

- **Estado:** Aceptado
- **Fecha:** 2026-11-21 (decisión, en la propuesta del proyecto) · documentado el 2026-12-11
- **Autor:** Albert

## Contexto

El diferencial de ScrumMate es un asistente que genera historias, criterios de aceptación, estimaciones y resúmenes de sprint, y responde preguntas sobre el proyecto. El proyecto exige un **LLM local**, sin APIs pagas y sin enviar datos del equipo a servicios externos. Tenía que funcionar en laptops de 8 a 16 GB de RAM, en Docker Compose y en Kubernetes, y las pruebas de CI no podían depender del modelo.

## Decisión

Usar **Ollama** como servidor del modelo, en su propio contenedor (`ollama/ollama`), con el modelo **`qwen2.5:3b`** por defecto (configurable en `Ollama:Model`). El backend habla con la IA siempre a través de interfaces:

| Pieza | Función |
| --- | --- |
| `ILlmProvider` | Contrato para pedir una respuesta JSON o un stream de texto y comprobar si el modelo está disponible |
| `OllamaProvider` | Implementación real: `POST /api/chat` con `format: "json"`, o `stream: true` para el chat |
| `FakeLlmProvider` | Implementación de prueba con respuestas fijas, para CI y pruebas de integración |
| `prompts/*.v1.md` | Plantillas versionadas en el repositorio; cambian por PR como el código |
| `LlmRespuestaValidator` | Valida el JSON del modelo; si falla se reintenta una vez y luego responde 502 |

Regla de diseño: **la IA solo sugiere**. Cada respuesta se guarda como sugerencia pendiente y nada cambia en el backlog hasta que el usuario la acepta (RN-10).

## Alternativas consideradas

- **API en la nube (OpenAI, Gemini, Claude):** mejor calidad, pero tiene costo, necesita internet y envía los datos del proyecto fuera; el enunciado pide un LLM local.
- **`llama3.2:3b`:** también cabe en la RAM objetivo y la propuesta lo deja como opción; se fijó `qwen2.5:3b` como predeterminado y se puede cambiar sin tocar código (`Ollama__Model`).
- **Modelos de 7B o más:** mejores respuestas, pero no caben con holgura en 8 GB junto con el resto de servicios y la demo sería lenta.
- **Llamar al modelo desde el frontend:** expondría el modelo y el prompt, y saltaría la validación y el registro de sugerencias.
- **LM Studio o llama.cpp directo:** sin imagen oficial tan simple ni API estable para el despliegue en contenedores.

## Consecuencias

- Los datos del proyecto no salen de la máquina y no hay costo por uso.
- La IA es opcional: si Ollama está apagado, la API sigue funcionando, `/health/ready` queda en `Degraded` y las funciones de IA responden 503.
- Un modelo de 3B a veces devuelve JSON inválido: por eso la validación, el reintento y el 502 controlado.
- El primer arranque descarga el modelo (≈1,9 GB, servicio `ollama-init`); para la demo hay que tenerlo descargado antes.
- Las pruebas no dependen del modelo gracias a `FakeLlmProvider` (principio de sustitución de Liskov).

## Dónde se aplicó

| Commit | Fecha | Qué hizo |
| --- | --- | --- |
| `5107a37` | 2026-11-26 | Esqueleto: servicio `ollama` y `ollama-init` en Compose, carpeta `prompts/` |
| `5bba2f5` | 2026-12-03 | `OllamaProvider`, `FilePromptRepository`, `LlmRespuestaValidator`, `/ia/estado` y health check ([RFC-A-08](../rfc/RFC-A-08-ia-conexion-ollama.md)) |
| `7652b0a` | 2026-12-04 | `AsistenteIaService`: historias, criterios, estimación, resumen, chat SSE, aceptar y rechazar ([RFC-A-09](../rfc/RFC-A-09-ia-asistente.md)) |
| `4607d74` | 2026-12-09 | `FakeLlmProvider` con respuestas fijas en las pruebas de integración ([RFC-A-10](../rfc/RFC-A-10-pruebas-integracion.md)) |
