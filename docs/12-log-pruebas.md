# Log de pruebas

**Responsable:** cada módulo registra sus ejecuciones · **Creado por:** Albert (Módulo A) · **Última actualización:** 2026-12-09

Registro de las ejecuciones de pruebas del proyecto: qué se probó, sobre qué commit, con qué resultado y dónde está la evidencia. Complementa al plan de pruebas (`docs/08-plan-pruebas.md`), que dice **qué** se debe probar; este documento dice **qué se probó y qué salió**.

## Cómo se ejecutan

| Suite | Comando | Dónde corre además |
| --- | --- | --- |
| Backend (xUnit) | `dotnet test backend/ScrumMate.sln` | CI en cada PR (`ci.yml` › backend), con reporte de cobertura |
| Frontend (Vitest) | `cd frontend && npm test` | CI en cada PR (`ci.yml` › frontend) |
| E2E (Playwright) | `cd e2e && npx playwright test` | `e2e.yml`: cada noche, a mano y en cada release |

Para repetir una ejecución sobre un commit concreto sin tocar tu rama:

```bash
git worktree add ../scrummate-70487e4 70487e4
cd ../scrummate-70487e4/backend
dotnet test ScrumMate.sln --logger trx
```

## 1. Re-ejecución histórica del Módulo A (2026-12-09)

Se volvieron a ejecutar las pruebas del backend **sobre cada commit exacto** del Módulo A, sin modificarlo, para dejar evidencia de cada cambio. Entorno: .NET SDK 8, Linux, configuración `Release`.

| # | Commit | Fecha | Cambio | RFC | Pruebas | ✅ Aprobadas | ⏸ Pendientes | ❌ Fallidas | Nuevas aprobadas |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `70487e4` | 2026-11-30 | chore(api): base de la API | [RFC-A-01](rfc/RFC-A-01-base-api-y-base-de-datos.md) | 19 | 0 | 19 | 0 | +0 |
| 2 | `b84684d` | 2026-11-30 | feat(db): esquema y migración inicial | [RFC-A-01](rfc/RFC-A-01-base-api-y-base-de-datos.md) | 19 | 0 | 19 | 0 | +0 |
| 3 | `db7baef` | 2026-11-30 | feat(auth): registro y login | [RFC-A-02](rfc/RFC-A-02-autenticacion.md) | 39 | 20 | 19 | 0 | +20 |
| 4 | `5d00eed` | 2026-11-30 | feat(proyectos): CRUD de proyectos | [RFC-A-03](rfc/RFC-A-03-proyectos-y-miembros.md) | 50 | 33 | 17 | 0 | +13 |
| 5 | `fbcb2ce` | 2026-11-30 | feat(proyectos): miembros y roles | [RFC-A-03](rfc/RFC-A-03-proyectos-y-miembros.md) | 60 | 44 | 16 | 0 | +11 |
| 6 | `03fbcef` | 2026-12-01 | feat(backlog) | [RFC-A-04](rfc/RFC-A-04-backlog.md) | 88 | 74 | 14 | 0 | +30 |
| 7 | `fb7235e` | 2026-12-02 | feat(sprints) | [RFC-A-05](rfc/RFC-A-05-sprints.md) | 107 | 100 | 7 | 0 | +26 |
| 8 | `31b18e2` | 2026-12-02 | feat(kanban) | [RFC-A-06](rfc/RFC-A-06-kanban.md) | 120 | 116 | 4 | 0 | +16 |
| 9 | `85194ca` | 2026-12-03 | feat(reportes) | [RFC-A-07](rfc/RFC-A-07-reportes.md) | 127 | 123 | 4 | 0 | +7 |
| 10 | `5bba2f5` | 2026-12-03 | feat(ia): conexión con Ollama | [RFC-A-08](rfc/RFC-A-08-ia-conexion-ollama.md) | 157 | 155 | 2 | 0 | +32 |
| 11 | `7652b0a` | 2026-12-04 | feat(ia): asistente | [RFC-A-09](rfc/RFC-A-09-ia-asistente.md) | 177 | 175 | 2 | 0 | +20 |
| — | `a20e5fe` | 2026-12-05 | `develop` = **v0.2.0** | — | 177 | 175 | 2 | 0 | — |

**Resultado:** los 11 commits compilan sin advertencias del compilador y **ninguno tiene pruebas fallidas**.

- Los commits 1 y 2 tienen 0 aprobadas porque eran la base (middleware, JWT, esquema): sus pruebas existían como **pendientes** (`Skip`) y se fueron activando en los commits siguientes. Se verificaron a mano contra PostgreSQL (ver RFC-A-01).
- En v0.2.0 quedaban 2 pendientes: las pruebas de integración de ejemplo (`AuthEndpointsTests`, `SprintsEndpointsTests`). Se reemplazaron por 28 pruebas reales en el commit 13 (`4607d74`, RFC-A-10); desde entonces el backend no tiene pruebas pendientes (ver sección 5).

### Detalle por clase de prueba en v0.2.0 (backend)

| Capa | Clase | Aprobadas | Pendientes |
| --- | --- | --- | --- |
| Integración | `AuthEndpointsTests` | 0 | 1 |
| Integración | `SprintsEndpointsTests` | 0 | 1 |
| Application | `IniciarSesionHandlerTests` | 3 | 0 |
| Application | `RegistrarUsuarioHandlerTests` | 2 | 0 |
| Application | `RegistrarUsuarioValidatorTests` | 5 | 0 |
| Application | `BacklogHandlersTests` | 6 | 0 |
| Application | `AceptarSugerenciaHandlerTests` | 7 | 0 |
| Application | `AsistenteIaServiceTests` | 7 | 0 |
| Application | `LlmRespuestaValidatorTests` | 10 | 0 |
| Application | `KanbanHandlersTests` | 5 | 0 |
| Application | `MiembrosHandlersTests` | 4 | 0 |
| Application | `ProyectosHandlersTests` | 5 | 0 |
| Application | `BurndownTests` | 5 | 0 |
| Application | `ReportesHandlersTests` | 2 | 0 |
| Application | `IniciarSprintHandlerTests` | 4 | 0 |
| Application | `SprintsHandlersTests` | 5 | 0 |
| Domain | `EpicaTests` | 5 | 0 |
| Domain | `HistoriaTests` | 30 | 0 |
| Domain | `ProyectoTests` | 15 | 0 |
| Domain | `SprintTests` | 17 | 0 |
| Domain | `SugerenciaIaTests` | 6 | 0 |
| Domain | `UsuarioTests` | 6 | 0 |
| Infrastructure | `JwtServiceTests` | 2 | 0 |
| Infrastructure | `PasswordHasherTests` | 2 | 0 |
| Infrastructure | `FilePromptRepositoryTests` | 12 | 0 |
| Infrastructure | `OllamaProviderTests` | 10 | 0 |

## 2. Módulo B, frontend (2026-12-09)

Ejecutado sobre `a20e5fe` (v0.2.0) con `npm ci` y `vitest run`: **88 de 88 pruebas aprobadas en 22 archivos**, 0 fallidas.

| Archivo | Aprobadas | Fallidas o saltadas |
| --- | --- | --- |
| `src/api/cliente.test.ts` | 2 | 0 |
| `src/components/auth/GuardRol.test.tsx` | 2 | 0 |
| `src/components/backlog/EditorCriterios.test.tsx` | 4 | 0 |
| `src/components/backlog/SelectorPuntos.test.tsx` | 4 | 0 |
| `src/components/ia/PanelIaHistorias.test.tsx` | 4 | 0 |
| `src/components/ia/ia.test.tsx` | 5 | 0 |
| `src/components/kanban/TableroKanban.test.tsx` | 3 | 0 |
| `src/components/layout/BarraLateral.test.tsx` | 2 | 0 |
| `src/components/sprints/FormSprint.test.tsx` | 2 | 0 |
| `src/components/ui/ui.test.tsx` | 7 | 0 |
| `src/hooks/useTablero.test.tsx` | 4 | 0 |
| `src/lib/formato.test.ts` | 4 | 0 |
| `src/lib/permisos.test.ts` | 6 | 0 |
| `src/lib/validaciones.test.ts` | 4 | 0 |
| `src/pages/AuthPages.test.tsx` | 4 | 0 |
| `src/pages/BacklogPage.test.tsx` | 3 | 0 |
| `src/pages/ConfiguracionPage.test.tsx` | 2 | 0 |
| `src/pages/HistoriaDetallePage.test.tsx` | 4 | 0 |
| `src/pages/ProyectosPage.test.tsx` | 3 | 0 |
| `src/pages/ReportesPage.test.tsx` | 7 | 0 |
| `src/pages/SprintsPages.test.tsx` | 10 | 0 |
| `src/routes/RutaProtegida.test.tsx` | 2 | 0 |

## 3. Módulo C, E2E (2026-12-09)

Las 6 pruebas de `e2e/tests/` (E2E-01 a E2E-06) están marcadas como `test.fixme`: **no se ejecutan todavía**. El workflow `e2e.yml` termina en verde, pero sin probar ningún flujo. Pendiente del Módulo C.

## 4. Ejecuciones en CI

Cada PR ejecuta `ci.yml` (backend, frontend y construcción de Docker). Ejemplo: el PR #18 (`develop` → `main`, release v0.2.0) pasó los 6 checks: CI backend, CI frontend, CI docker, Docs, CD staging publicar y CD staging desplegar. El historial completo está en la pestaña **Actions** del repositorio.

## 5. Registro de nuevas ejecuciones

Cada commit nuevo añade aquí una fila con el resultado de sus pruebas y su RFC.

| Fecha | Commit | Módulo | RFC | Backend | Frontend | E2E | Evidencia |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 2026-12-09 | `fb4d540` (`docs(rfc)`) | A | RFC-A-01 a A-09 | 175 ✅ · 2 ⏸ · 0 ❌ | 88 ✅ | 6 ⏸ | Secciones 1 a 3 |
| 2026-12-09 | `4607d74` (`test(api)`) | A | [RFC-A-10](rfc/RFC-A-10-pruebas-integracion.md) | Unit 175 ✅ · Integración 28 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-10 § Evidencia |
| 2026-12-10 | `4a53c11` (`feat(api)`) | A | [RFC-A-11](rfc/RFC-A-11-datos-demo.md) | Unit 175 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-11 § Evidencia |
| 2026-12-10 | `3fb1868` (`test(api)`) | A | [RFC-A-12](rfc/RFC-A-12-cobertura-application.md) | Unit 225 ✅ · Integración 31 ✅ · 0 ❌ · Application 88,9 % | sin cambios | sin cambios | RFC-A-12 § Evidencia |
| 2026-12-11 | `aca7984` (`docs(api)`) | A | [RFC-A-13](rfc/RFC-A-13-documentacion-tecnica.md) | Unit 225 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-13 § Evidencia |
| 2026-12-11 | `7337db3` (`docs(adr)`) | A | [RFC-A-14](rfc/RFC-A-14-adr-y-plantilla-pr.md) | Unit 225 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-14 § Evidencia |
| 2026-12-11 | _este commit_ (`docs`) | Todos | [RFC-A-15](rfc/RFC-A-15-prd-changelog-informe.md) | Unit 225 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-15 § Evidencia |
| 2026-12-11 | `722d2f5` (`docs(rfc)`) | B | [RFC-B-01](rfc/RFC-B-01-frontend-modulo-b.md) | sin cambios | 88 ✅ · 0 ❌ · tipos y lint sin errores | sin cambios | RFC-B-01 § Evidencia |
