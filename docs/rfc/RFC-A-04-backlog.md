# RFC-A-04: Backlog: épicas, historias, criterios y estimación

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-12-01 · **RFC redactado:** 2026-12-09
- **Commits:** `03fbcef` feat(backlog): épicas, historias, criterios y estimación
- **Integración en `develop`:** merge `77d89de (PR #5)` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

El Product Owner necesita mantener un backlog ordenado de historias con criterios de aceptación, y el equipo estimarlas antes de planificar.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Épicas | Con color en hexadecimal (por defecto `#4F46E5`). |
| Historias | Crear, editar, eliminar (no si está en un sprint), reordenar el backlog completo. |
| Criterios | Formato Dado / Cuando / Entonces, hasta 500 caracteres por campo. |
| Estimación | Cualquier miembro estima; solo valores Fibonacci. |
| Ids | Los genera el dominio (`ValueGeneratedNever`). |

**Endpoints:**

- `GET/POST /api/v1/proyectos/{id}/epicas`
- `GET/POST /api/v1/proyectos/{id}/historias`
- `PUT /api/v1/proyectos/{id}/backlog/orden`
- `GET/PUT/DELETE /api/v1/historias/{id}`
- `PATCH /api/v1/historias/{id}/estimacion`
- `POST /api/v1/historias/{id}/criterios`

**Reglas de negocio:** **RN-02** solo el PO gestiona el backlog (403) · **RN-04** puntos 1, 2, 3, 5, 8, 13 o 21 (409).

## Impacto en contrato de API, base de datos o prompts

- **API:** Contratos `EpicaDto`, `HistoriaDto`, `CriterioDto`.
- **Base de datos:** Sin migración; snapshot actualizado por `ValueGeneratedNever`.
- **Prompts:** Ninguno.

## Alternativas

- Ids generados por la base de datos: EF los trataba como existentes y hacía UPDATE en lugar de INSERT al agregar criterios; se movió la generación al dominio.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `03fbcef` | 88 | 74 | 14 | 0 |

**Verificación manual en su momento:** De punta a punta: RN-02 con un usuario no PO (403), RN-04 con 4 puntos (409), reordenar con la lista incompleta (409), eliminar una historia en sprint (409).

**Defectos encontrados y corregidos antes de integrar:**

- Criterios nuevos no se insertaban (Guid tratado como generado por la BD); corregido y comprobado insertando criterios de punta a punta.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
