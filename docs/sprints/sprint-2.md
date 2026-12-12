# Sprint 2 · Scrum

**Meta:** ciclo de sprint completo.

## Planificación

| Integrante | Compromiso |
| --- | --- |
| Albert | Sprints, Kanban, historial de estados, reglas RN-01, RN-03 y RN-05 a RN-08, pruebas de integración |
| Eliana | Sprints, planificación, tablero Kanban con arrastrar y soltar, detalle de historia |
| Ezequiel | Publicación en GHCR, `cd-staging.yml`, plan de pruebas, E2E-01 a E2E-03 |

## Resultado

| Integrante | Entregado |
| --- | --- |
| Albert | Sprints con planificación, inicio y cierre; tablero Kanban, cambio de estado e historial (PR #10). Adelantó reportes y la conexión con Ollama |
| Eliana | Frontend completo del Módulo B (sprints, planificación, Kanban, detalle de historia, reportes e IA) en su rama, alineado con la API de `develop` |
| Ezequiel | CODEOWNERS, ADR-003, retrospectiva del Sprint 0, plan de pruebas, reporte de cobertura en el CI y publicación de imágenes en GHCR en cada merge a `develop` (PR #15). E2E-01 y E2E-02 escritas |

## Retrospectiva

- **Qué salió bien:**
  - El workflow "CD staging" publica las imágenes `api` y `web` en GHCR en cada merge, sin intervención manual.
  - El CI muestra la cobertura de las pruebas del backend en cada PR.
  - El plan de pruebas deja claro qué prueba cada integrante.
- **Qué mejorar:**
  - Las pruebas E2E dependen del frontend, que todavía no está en `develop`.
  - Algunos cambios del Módulo A entraron a `develop` sin PR.
  - Faltan las etiquetas y el tablero en GitHub Projects.
- **Acciones:**
  1. Integrar el frontend en `develop` para poder ejecutar E2E-01 a E2E-03.
  2. Activar el ruleset de protección de ramas (lo hace Albert, dueño del repositorio).
  3. Ezequiel crea las etiquetas y el tablero en GitHub Projects.
