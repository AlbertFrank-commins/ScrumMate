# RFC-B-01: Frontend completo del Módulo B

- **Autor:** Eliana (Módulo B)
- **Módulos afectados:** A, B, C
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-02 · **Revisado:** 2026-12-11
- **Commits:** `ad87b66` (`feat(web): implementar el frontend completo del Módulo B`) y `9f58ef3` (`fix(web): alinear tipos y nulos con la API publicada en develop`); entraron a `develop` con el PR #12 (`a20e5fe`, v0.2.0)

## Problema

ScrumMate necesita una interfaz web para que el equipo gestione proyectos con Scrum: iniciar sesión, organizar el backlog, planificar y ejecutar sprints en un tablero Kanban, usar el asistente de IA local y medir el avance. El frontend solo puede hablar con la API del Módulo A, que todavía está en construcción, así que también necesita trabajar con datos simulados y dejar por escrito qué formatos de la API espera.

## Propuesta

Una SPA en `frontend/` con React 18, TypeScript, Vite y Tailwind (ver ADR-005), organizada así:

| Área | Qué incluye | Reglas que refleja en la interfaz |
| --- | --- | --- |
| Base de la interfaz | Componentes `Button`, `Input`, `Modal`, `Badge`, `Card`, `Toast` y `Spinner`; `lib/formato.ts`; `lib/permisos.ts` con `puede(rol, accion)` | RN-02, RN-03 (solo muestra u oculta botones) |
| Autenticación | Cliente Axios con JWT y manejo de 401 y `ProblemDetails`; `LoginPage`, `RegistroPage`, `RutaProtegida`, `GuardRol` | — |
| Proyectos | `ProyectoLayout`, `ProyectosPage`, `ConfiguracionPage` (miembros y roles) | RN-09 |
| Backlog | `BacklogPage` ordenable con `@dnd-kit`, filtros por épica, `HistoriaDetallePage` con puntos, responsable y criterios | RN-02, RN-04, RN-07 |
| Sprints y Kanban | `SprintsPage`, `PlanificarSprintPage`, `TableroPage` con arrastrar y soltar y reversión si la API responde 409 | RN-01, RN-03, RN-05, RN-06, RN-07, RN-08 |
| Asistente IA | Panel de historias en el Backlog, sugerir criterios y estimación, resumen del sprint y chat con streaming SSE; todo marcado como "Sugerido por IA" | RN-10 |
| Reportes | `ReportesPage` con burndown, velocidad, historias por estado y resumen IA (Recharts, con tabla accesible) | — |
| Datos simulados | Handlers de MSW para todos los endpoints, con las mismas reglas de negocio, para trabajar sin backend | RN-01 a RN-10 |
| Documentación | ADR-005, `docs/02-historias.md`, `docs/06-mapa-navegacion.md`, `docs/07-guia-ui-ux.md` | — |

Calidad: 88 pruebas con Vitest, React Testing Library y MSW; typecheck y lint sin errores. Cada pantalla tiene estados de cargando, vacío, error y éxito.

## Impacto en contrato de API, base de datos o prompts

**Sí afecta el contrato de la API (Módulo A).** El manual no definía estos formatos, así que el frontend los propuso. El 2026-12-11 se compararon con la API ya implementada en `develop` (`55ecbe7`):

| # | Formato que usa el frontend | En la API (`develop`) | Estado |
| --- | --- | --- | --- |
| 1 | `GET /proyectos` devuelve por proyecto `miRol` y `cantidadMiembros` | `ProyectoResumenDto(Id, Nombre, Descripcion, MiRol, CantidadMiembros)` | Coincide |
| 2 | `GET /historias/{id}` devuelve `{ historia, criterios }` | `HistoriaDetalleDto(Historia, Criterios)` | Coincide |
| 3 | `PUT /proyectos/{id}/backlog/orden` recibe `{ historiaIds }` | `ReordenarBacklogCommand(ProyectoId, HistoriaIds)` | Coincide |
| 4 | `PATCH /historias/{id}/estado` recibe `{ nuevoEstado }` | `CambiarEstadoHistoriaCommand(NuevoEstado)` | Coincide |
| 5 | `GET /sprints/{id}/tablero` devuelve `{ sprintId, columnas: [{ estado, puntos, historias }] }`; fechas `YYYY-MM-DD` | `TableroDto(SprintId, Columnas)`, `ColumnaDto(Estado, Puntos, Historias)`; fechas `DateOnly` | Coincide |
| 6 | `POST /proyectos/{id}/ia/historias` recibe `{ idea }` | `GenerarHistoriasCommand(Idea)` | Coincide |
| 7 | `POST /ia/sugerencias/{id}/aceptar` recibe `{ salidaEditadaJson }` | `AceptarSugerenciaCommand(SalidaEditadaJson)` (opcional) | Coincide |
| 8 | `POST /proyectos/{id}/ia/chat` recibe `{ pregunta }` y responde SSE que termina con `data: [DONE]` | Cada evento es `data: "<fragmento en JSON>"` y el último `data: [DONE]` | Coincide: el frontend decodifica el fragmento si viene como cadena JSON y, si no, lo usa tal cual |
| 9 | "Historias por estado" en Reportes | Existe `GET /proyectos/{id}/resumen-estados` (`ResumenEstadosDto(PorHacer, EnProgreso, EnRevision, Hecho)`) | Ver corrección abajo |

**Corrección del punto 9.** La versión anterior de este RFC decía que "Historias por estado" no tenía endpoint. Albert lo agregó en RFC-A-07 (`85194ca`). Ese endpoint cuenta las historias **de todo el proyecto** y **sin puntos**, mientras que Reportes muestra el estado **del sprint elegido**, con historias y puntos por columna. Por eso Reportes sigue calculando ese panel con `GET /sprints/{id}/tablero`, que ya trae las dos cosas, y no se cambia código. Si más adelante se quiere un resumen de todo el proyecto, se usaría `resumen-estados` en otra tarjeta.

No cambia la base de datos ni los prompts.

**Módulo C:** este RFC queda en `docs/rfc/`, carpeta de Ezequiel, y necesita su aprobación. `docs/02-historias.md` incluye historias de los Módulos A (HU-25) y C (HU-29 a HU-31) que Albert y Ezequiel deben revisar.

## Alternativas

- **Next.js o Angular en lugar de React con Vite:** descartadas en ADR-005 (no se necesita SSR; más configuración).
- **Esperar a que la API exista para construir las pantallas:** bloquearía al Módulo B; MSW permite avanzar y probar las reglas desde ya.
- **Guardar directamente lo que genera la IA:** viola RN-10; por eso todo pasa por Aceptar.
- **WebSocket para el chat:** el manual ya fija SSE.
- **Validar permisos solo en el backend:** la interfaz mostraría botones que siempre fallan con 403.

## Evidencia de pruebas

Ejecutado el 2026-12-11 sobre `develop` (`55ecbe7`), con `npm ci` en `frontend/` (ver `docs/12-log-pruebas.md`, sección 5):

| Verificación | Comando | Resultado |
| --- | --- | --- |
| Pruebas (Vitest + RTL + MSW) | `npm test` | 88 de 88 aprobadas en 22 archivos, 0 fallidas |
| Tipos | `npx tsc --noEmit` | Sin errores |
| Lint | `npm run lint` | Sin errores ni advertencias |

Desde la ejecución anterior (sección 2 del log, sobre v0.2.0) solo cambió `frontend/nginx.conf` (Módulo C); el código del frontend es el mismo.

**Verificación del contrato:** cada fila de la tabla de impacto se comprobó contra los DTO y controladores de `backend/src` en `55ecbe7`.

**Defectos encontrados:** ninguno.

## Votación del equipo

- [ ] Albert
- [x] Eliana
- [ ] Ezequiel

_Albert y Ezequiel marcan su casilla al aprobar el PR; con los tres votos el estado pasa a "Aprobado"._
