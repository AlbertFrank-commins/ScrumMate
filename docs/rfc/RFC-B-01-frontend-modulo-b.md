# RFC-B-01: Frontend completo del Módulo B

- **Autor:** Eliana (Módulo B)
- **Módulos afectados:** A, B, C
- **Estado:** En discusión
- **Fecha:** 2026-12-02
- **Commit:** `feat(web): implementar el frontend completo del Módulo B` (rama `feature/modulo-b-frontend`)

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

**Sí afecta el contrato de la API (Módulo A).** El manual no define estos formatos, así que el frontend asume lo siguiente. Albert debe confirmarlo o proponer otra forma antes de implementar los endpoints:

1. `GET /proyectos` devuelve por proyecto `miRol` y `cantidadMiembros`.
2. `GET /historias/{id}` devuelve `{ historia, criterios }`.
3. `PUT /proyectos/{id}/backlog/orden` recibe `{ historiaIds }`.
4. `PATCH /historias/{id}/estado` recibe `{ nuevoEstado }`.
5. `GET /sprints/{id}/tablero` devuelve `{ sprintId, columnas: [{ estado, puntos, historias }] }`; las fechas de sprint se envían como `YYYY-MM-DD`.
6. `POST /proyectos/{id}/ia/historias` recibe `{ idea }`.
7. `POST /ia/sugerencias/{id}/aceptar` recibe `{ salidaEditadaJson }`: la salida de la IA con la misma forma que devuelve el prompt (por ejemplo `{"historias":[...]}`), ya editada por el usuario.
8. `POST /proyectos/{id}/ia/chat` recibe `{ pregunta }` y responde eventos SSE `data: <fragmento>` que terminan con `data: [DONE]`.
9. "Historias por estado" (`ObtenerResumenEstadosQuery`) no tiene endpoint en el manual; mientras no exista, se calcula con el tablero del sprint activo.

No cambia la base de datos ni los prompts.

**Módulo C:** este RFC queda en `docs/rfc/`, carpeta de Ezequiel, y necesita su aprobación. `docs/02-historias.md` incluye historias de los Módulos A (HU-25) y C (HU-29 a HU-31) que Albert y Ezequiel deben revisar.

## Alternativas

- **Next.js o Angular en lugar de React con Vite:** descartadas en ADR-005 (no se necesita SSR; más configuración).
- **Esperar a que la API exista para construir las pantallas:** bloquearía al Módulo B; MSW permite avanzar y probar las reglas desde ya.
- **Guardar directamente lo que genera la IA:** viola RN-10; por eso todo pasa por Aceptar.
- **WebSocket para el chat:** el manual ya fija SSE.
- **Validar permisos solo en el backend:** la interfaz mostraría botones que siempre fallan con 403.

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [ ] Ezequiel
