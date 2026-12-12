# Sprint 3 · IA

**Meta:** asistente de IA funcionando en local e integración completa del frontend.

## Planificación

| Integrante | Compromiso |
| --- | --- |
| Albert | Conexión con Ollama, plantillas de prompts y asistente (historias, criterios, estimación, resumen y chat) |
| Eliana | Integrar el frontend completo en `develop`: panel IA, sugerencias y chat |
| Ezequiel | Ollama con el modelo en Compose y en Kubernetes, despliegue en kind, release automatizado y E2E-01 a E2E-03 |

## Resultado

| Integrante | Entregado |
| --- | --- |
| Albert | Conexión con Ollama y plantillas de prompts (RFC-A-08) y asistente de IA (RFC-A-09). Después, RFC retroactivos y log de pruebas (PR #19) y pruebas de integración contra PostgreSQL (PR #20) |
| Eliana | Frontend completo del Módulo B fusionado en `develop` (PR #12) y publicado en `main` con la versión `v0.2.0` |
| Ezequiel | Imagen y Job de migraciones, Job del modelo de IA, despliegue en kind con prueba de humo, `release.yml` completo, E2E-01 y E2E-02, documentos 09 y 10, ADR-006 y ADR-007. Publicó la versión `v0.1.0` (PR #17) |

## Retrospectiva

- **Qué salió bien:**
  - La aplicación funciona de punta a punta con Docker: registro, proyectos, backlog, sprints, Kanban, reportes y asistente de IA.
  - Las reglas de negocio se verificaron por la web: RN-01, RN-06 y RN-07 bloquean lo que deben.
  - `main` ya tiene dos versiones publicadas (`v0.1.0` y `v0.2.0`).
- **Qué mejorar:**
  - El trabajo del Módulo C quedó varios días en su rama sin abrir PR, y el equipo no lo veía en `develop`.
  - Faltaban los RFC y el log de pruebas de cada cambio; el Módulo A los completó de forma retroactiva.
  - El modelo de IA tarda entre 20 y 60 segundos en CPU: la interfaz necesita indicar que está trabajando.
  - Las ramas siguen sin protección: los merges no exigen aprobación.
- **Acciones:**
  1. Cada integrante abre su PR en cuanto termina una tarea, con su RFC y su fila en `docs/12-log-pruebas.md`.
  2. Ezequiel completa E2E-03 a E2E-06 y guarda los resultados de las pruebas como artefacto en el CI.
  3. Eliana agrega el indicador de carga y el estado de la IA en el asistente (RFC-B-02).
  4. Albert activa el ruleset de protección de `main` y `develop`.
