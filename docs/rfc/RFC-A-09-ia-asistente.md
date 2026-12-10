# RFC-A-09: IA: asistente (historias, criterios, estimación, resumen y chat)

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-04 · **RFC redactado:** 2026-12-09
- **Commits:** `7652b0a` feat(ia): asistente: historias, criterios, estimación, resumen y chat
- **Integración en `develop`:** merge `9104c41` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

El equipo quiere ayuda de la IA para redactar historias y criterios, estimar y resumir el sprint, pero nada generado por un modelo debe entrar en el backlog sin que una persona lo revise.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Servicio | `AsistenteIaService`: contexto + plantilla + modelo + validación con un reintento. |
| Sugerencias | Cada respuesta se guarda en `sugerencias_ia` como pendiente, con modelo y duración. |
| Aceptar / rechazar | Al aceptar (con versión editada opcional) se crean historias, criterios o la estimación. |
| Chat | Streaming SSE (`data: "..."` y `data: [DONE]`). |

**Endpoints:**

- `POST /api/v1/proyectos/{id}/ia/historias`
- `POST /api/v1/historias/{id}/ia/criterios` · `/ia/estimacion`
- `POST /api/v1/sprints/{id}/ia/resumen`
- `POST /api/v1/proyectos/{id}/ia/chat` (SSE)
- `POST /api/v1/ia/sugerencias/{id}/aceptar` · `/rechazar`

**Reglas de negocio:** **RN-10** las sugerencias no se guardan como datos hasta aceptarlas; no se aceptan dos veces (409).

## Impacto en contrato de API, base de datos o prompts

- **API:** 7 endpoints nuevos; formato SSE acordado con el frontend.
- **Base de datos:** Migración `20261205025839_SugerenciaObjetivo`: `sugerencias_ia.objetivo_id` e índice `(proyecto_id, tipo)`.
- **Prompts:** Usa `generar-historias`, `generar-criterios`, `estimar`, `resumir-sprint` y `chat-proyecto` (v1).

## Alternativas

- Guardar directamente lo que propone la IA: incumple RN-10.
- WebSockets para el chat: SSE es más simple y suficiente para un solo sentido.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `7652b0a` | 177 | 175 | 2 | 0 |

**Verificación manual en su momento:** 20 comprobaciones de punta a punta contra PostgreSQL con un Ollama simulado (RN-10, reintento, permisos, SSE, 400/403/409/502/503) y regresión de sprints, Kanban y reportes.

**Defectos encontrados y corregidos antes de integrar:**

- Aceptar una sugerencia ya aceptada llegaba a crear historias antes del error; ahora se comprueba primero.
- El cuerpo se enviaba a Ollama sin `Content-Length`; ahora siempre lo lleva.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
