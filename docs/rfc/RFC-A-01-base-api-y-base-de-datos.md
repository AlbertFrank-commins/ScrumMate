# RFC-A-01: Base de la API y esquema de la base de datos

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A (afecta a B y C: formato de errores y conexión a la BD)
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-11-30 · **RFC redactado:** 2026-12-09
- **Commits:** `70487e4` chore(api): base de la API: errores, validación y JWT, `b84684d` feat(db): esquema de base de datos y migración inicial
- **Integración en `develop`:** merge `550e89c (PR #4)` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

Los tres módulos necesitaban una API que respondiera siempre igual (errores, validación, autenticación) y un esquema de base de datos estable antes de programar cualquier funcionalidad. Sin eso, cada caso de uso inventaría su propio formato de error y el frontend no podría tratarlos de forma uniforme.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Errores | `ManejoErroresMiddleware`: toda excepción sale como `ProblemDetails` (RFC 7807) en español: 400 validación, 401, 403, 404, 409 regla de negocio, 500. |
| Validación | `ValidationBehavior` de MediatR + FluentValidation: cada comando se valida antes de su handler. |
| Autenticación | JWT HS256 (claims `sub`, `email`, `name`), botón *Authorize* en Swagger, `IUsuarioActual`. |
| Base de datos | EF Core 8 + PostgreSQL 16, 9 tablas en `snake_case`, enums como `smallint`, `jsonb` para la salida de la IA. |
| Restricciones en BD | Checks `ck_historias_puntos_fibonacci` (RN-04) y `ck_sprints_fechas` (RN-08); índice único parcial `ux_sprints_un_activo_por_proyecto` (RN-01). |
| Migraciones | Migración `20261128035146_Inicial`; en Development se aplica sola al arrancar. |

**Endpoints:**

- `GET /health` (la API está viva)
- `/swagger` (documentación interactiva)

**Reglas de negocio:** Deja preparadas en la base de datos RN-01, RN-04 y RN-08 (las aplica el dominio en commits posteriores).

## Impacto en contrato de API, base de datos o prompts

- **API:** Formato de error común para todos los endpoints (`title`, `status`, `detail`, `errors`).
- **Base de datos:** Esquema completo inicial (9 tablas) y migración `Inicial`.
- **Prompts:** Ninguno.

## Alternativas

- Errores con un formato propio en vez de `ProblemDetails`: descartado, el estándar ya lo entiende el cliente Axios.
- `dotnet ef` en cada PC para crear migraciones: se generó con un proyecto auxiliar para no exigir la herramienta global.
- Ids autoincrementales: se usan `Guid` generados por el dominio (ver RFC-A-04).

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `70487e4` | 19 | 0 | 19 | 0 |
| `b84684d` | 19 | 0 | 19 | 0 |

**Verificación manual en su momento:** Compilación, migración aplicada sobre PostgreSQL 16 y revisión de tablas, índices y checks con `psql`. Estos dos commits no tenían aún pruebas propias: las suyas estaban marcadas como pendientes y se activaron en los commits siguientes.

**Defectos encontrados y corregidos antes de integrar:**

- El nombre `AsignadoAId` salía como `asignado_aid`; se corrigió la conversión a `snake_case` con siglas y se regeneró la migración.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [x] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
