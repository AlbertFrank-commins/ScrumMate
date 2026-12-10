# RFC-A-05: Sprints: planificar, iniciar y cerrar

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-02 · **RFC redactado:** 2026-12-09
- **Commits:** `fb7235e` feat(sprints): planificar, iniciar y cerrar sprints
- **Integración en `develop`:** merge `affcef6` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

Scrum trabaja por iteraciones: hay que crear sprints, meter historias estimadas, iniciarlos y cerrarlos devolviendo lo pendiente.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Crear | Nombre, meta y fechas; estado `Planificado`. |
| Planificar | Meter y quitar historias del backlog. |
| Iniciar / cerrar | `Planificado → Activo → Cerrado`; al cerrar, lo no terminado vuelve al backlog como Por hacer. |
| Carreras | Si dos personas inician a la vez, el índice único responde 409 RN-01 (no 500). |

**Endpoints:**

- `GET/POST /api/v1/proyectos/{id}/sprints`
- `GET /api/v1/sprints/{id}`
- `POST /api/v1/sprints/{id}/iniciar` · `/cerrar`
- `POST/DELETE /api/v1/sprints/{id}/historias/{historiaId}`

**Reglas de negocio:** **RN-01** un sprint activo · **RN-03** solo el Scrum Master · **RN-05** historia sin puntos no entra · **RN-06** no se cierra con historias en revisión · **RN-08** de 7 a 28 días.

## Impacto en contrato de API, base de datos o prompts

- **API:** Contrato `SprintDto` con puntos comprometidos y completados; `POST` responde `{ id }`.
- **Base de datos:** Sin migración (esquema del commit 2).
- **Prompts:** Ninguno.

## Alternativas

- Validar RN-08 en FluentValidation (400): se dejó en el dominio (409) como el resto de reglas.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `fb7235e` | 107 | 100 | 7 | 0 |

**Verificación manual en su momento:** De punta a punta con PO, SM y Dev: 3×200, 7×204, 1×400, 3×403, 2×404 y 12×409, todos los esperados. Prueba de concurrencia: 6 inicios simultáneos → 1 sprint activo y 5 respuestas 409, ninguna 500.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [x] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
