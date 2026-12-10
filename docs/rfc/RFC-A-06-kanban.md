# RFC-A-06: Tablero Kanban, cambio de estado e historial

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-02 · **RFC redactado:** 2026-12-09
- **Commits:** `31b18e2` feat(kanban): tablero, cambio de estado e historial
- **Integración en `develop`:** merge `0e46bf0` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

Durante el sprint el equipo mueve las historias por columnas; hay que impedir dar por terminada una historia sin revisar sus criterios y guardar cada movimiento para el burndown.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Tablero | 4 columnas fijas con sus historias y puntos. |
| Estado | Movimiento libre entre Por hacer, En progreso y En revisión; a Hecho solo con RN-07; se puede reabrir. |
| Historial | Cada cambio guarda estado anterior, nuevo, usuario y fecha UTC. |
| Asignación | Solo a miembros del proyecto. |
| Errores 400 | Cuerpo ilegible (enum, fecha o JSON) → 400 en español con el campo. |

**Endpoints:**

- `GET /api/v1/sprints/{id}/tablero`
- `PATCH /api/v1/historias/{id}/estado`
- `PATCH /api/v1/historias/{id}/asignacion`
- `PATCH /api/v1/criterios/{id}`

**Reglas de negocio:** **RN-07** a Hecho solo desde En revisión y con todos los criterios cumplidos; no se desmarcan criterios de una historia Hecho.

## Impacto en contrato de API, base de datos o prompts

- **API:** Contrato `TableroDto`; los PATCH devuelven el objeto actualizado.
- **Base de datos:** Usa `historial_estados` (sin migración).
- **Prompts:** Ninguno.

## Alternativas

- Calcular el burndown sin historial (solo estado actual): no permite ver el avance día a día.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `31b18e2` | 120 | 116 | 4 | 0 |

**Verificación manual en su momento:** De punta a punta con 4 usuarios (uno ajeno): 7×200, 2×204, 1×400, 2×403, 2×404 y 7×409; historial revisado en la BD; regresión de sprints sin cambios.

**Defectos encontrados y corregidos antes de integrar:**

- Un cuerpo vacío provocaba un 500 en la nueva respuesta de 400; se corrigió antes de entregar.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
