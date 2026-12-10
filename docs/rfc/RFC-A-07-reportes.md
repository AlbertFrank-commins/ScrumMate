# RFC-A-07: Reportes: burndown, velocidad y resumen por estado

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-03 · **RFC redactado:** 2026-12-09
- **Commits:** `85194ca` feat(reportes): burndown, velocidad y resumen por estado
- **Integración en `develop`:** merge `349a565` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

El equipo necesita ver el avance del sprint (burndown), su capacidad (velocidad) y el estado del proyecto.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Burndown | Un punto por día: puntos restantes (desde el historial) contra la línea ideal; `null` en días futuros. |
| Velocidad | Comprometidos y completados de cada sprint cerrado. |
| Resumen | Historias del proyecto por estado. |
| Puntos al cierre | Se guardan al cerrar el sprint, porque lo pendiente vuelve al backlog. |

**Endpoints:**

- `GET /api/v1/sprints/{id}/burndown`
- `GET /api/v1/proyectos/{id}/velocidad`
- `GET /api/v1/proyectos/{id}/resumen-estados`

**Reglas de negocio:** Ninguna nueva; usa RN-06 (lo pendiente vuelve al backlog).

## Impacto en contrato de API, base de datos o prompts

- **API:** Contratos `BurndownDto`, `VelocidadDto`, `ResumenEstadosDto`.
- **Base de datos:** Migración `20261203180345_SprintPuntosAlCierre`: columna `sprints.puntos_comprometidos_al_cierre` y su check.
- **Prompts:** Ninguno.

## Alternativas

- Sin guardar los puntos al cierre: la velocidad mostraba comprometidos = completados.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `85194ca` | 127 | 123 | 4 | 0 |

**Verificación manual en su momento:** Migración probada sobre una BD con datos y sobre una vacía; reportes de punta a punta (sprint cerrado, activo y planificado); regresión de sprints y Kanban.

**Defectos encontrados y corregidos antes de integrar:**

- Un sprint cerrado después de su fecha de fin no bajaba en el burndown; el último día incluye ahora lo terminado.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
