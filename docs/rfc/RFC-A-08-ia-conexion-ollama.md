# RFC-A-08: IA: conexión con Ollama y plantillas de prompts

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, C (salud y despliegue)
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-03 · **RFC redactado:** 2026-12-09
- **Commits:** `5bba2f5` feat(ia): conexión con Ollama y plantillas de prompts
- **Integración en `develop`:** merge `6cd58b2` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

El asistente debe usar un modelo local (ADR-002) sin que su caída afecte al resto de la aplicación, y con prompts versionados como elementos de configuración.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Cliente | `OllamaProvider`: `/api/chat` con JSON o en streaming (NDJSON) y `/api/tags`. |
| Prompts | `FilePromptRepository` lee `prompts/*.vN.md`, quita la cabecera y rellena variables; falla si falta una. |
| Validación | `LlmRespuestaValidator` extrae el JSON (aunque venga en ```json```) y dice qué campo falla. |
| Errores | IA no disponible → 503; respuesta inválida → 502. |
| Salud | `GET /ia/estado` y `/health/ready` con Ollama (Degraded si no responde). |

**Endpoints:**

- `GET /api/v1/ia/estado`
- `GET /health/ready`

**Reglas de negocio:** Ninguna nueva.

## Impacto en contrato de API, base de datos o prompts

- **API:** Nuevos códigos 502/503 para la IA.
- **Base de datos:** Ninguno.
- **Prompts:** Las 5 plantillas existentes se validan en una prueba (variables declaradas = usadas).

## Alternativas

- Servicio de IA en la nube: descartado por privacidad y coste (ADR-002).
- `/health` con Ollama: tumbaría la API en Kubernetes si la IA cae; se usa `/health/ready` con Degraded.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `5bba2f5` | 157 | 155 | 2 | 0 |

**Verificación manual en su momento:** Probado con Ollama apagado, sin el modelo y listo; con el modelo real `qwen2.5:3b` en Docker en el equipo de Albert, `/health/ready` respondió Healthy (2026-12-03).

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [x] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
