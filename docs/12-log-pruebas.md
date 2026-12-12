# Log de pruebas

**Responsable:** cada módulo registra sus ejecuciones · **Creado por:** Albert (Módulo A) · **Última actualización:** 2026-12-12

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

### 2.1 Prueba manual con los usuarios demo (2026-12-11)

Recorrido de todas las pantallas contra la app real levantada con `docker compose up -d --build` sobre `c594341` (`develop` en `fdac988` + RFC-B-01), con los datos de `DbSeeder` y el modelo `qwen2.5:3b`. Entorno: Windows 11, Docker Desktop 4.102, navegador Chromium, ventana de 1366 × 768. Responsable: Eliana (Módulo B).

| Pantalla | PO (`po@`) | SM (`sm@`) | Dev (`dev@`) | Resultado |
| --- | --- | --- | --- | --- |
| Login | Campos vacíos, contraseña incorrecta y entrada correcta | Entrada correcta | Entrada correcta | ✅ |
| Proyectos | Lista con rol y 3 miembros | Igual | Igual | ✅ |
| Backlog | Filtros por épica, "Nueva historia" y panel IA visibles | Sin "Nueva historia" ni panel IA | Igual que SM | ✅ (ver B-04) |
| Detalle de historia | Estimar, asignar, marcar y agregar criterio | Estimar y asignar | — | ⚠️ B-02 |
| Sprints | Sin crear ni iniciar | Crear (RN-08 valida 1 a 4 semanas), iniciar con otro activo → RN-01 | Solo "Ver tablero" | ✅ |
| Planificar sprint | — | Agregar y quitar, contador de puntos, historias sin estimar bloqueadas (RN-05) | Solo lectura | ✅ |
| Tablero | Mover En revisión → Hecho (criterios cumplidos); En progreso → Hecho → RN-07 y la tarjeta vuelve | Cerrar con historias en revisión → RN-06 | Mover tarjetas, sin "Cerrar sprint" | ✅ (ver B-03) |
| Reportes | Indicadores, burndown, velocidad, historias por estado | — | — | ✅ (ver B-05, B-06) |
| Configuración | Datos y miembros; quitar el único PO → RN-09 | Sin enlace | Solo lectura con aviso | ✅ |
| IA: generar historias | 3 sugerencias en 18 s; descartar 2 y aceptar 1 la crea en el backlog (RN-10) | — | — | ✅ |
| IA: sugerir criterios | 4 criterios en 19 s; "Aceptar" los agrega | — | — | ✅ |
| IA: sugerir estimación | — | Falla siempre (502) | Falla siempre (502) | ❌ A-01 |
| IA: resumen del sprint | — | Generado en 18 s con "Sugerido por IA" | — | ✅ |
| IA: chat | — | Respuesta en streaming en 12 s | — | ✅ |

**Defectos del Módulo B (frontend):**

| ID | Severidad | Defecto | Cómo reproducirlo |
| --- | --- | --- | --- |
| B-01 | Media | Los `Toast` no se cierran solos: se quedan hasta pulsar ×, se acumulan entre pantallas y el error de login sigue visible después de entrar | Entrar con contraseña incorrecta y luego con la correcta |
| B-02 | Media | El formulario "Agregar criterio" se muestra a SM y Dev, pero la API responde 403 (RN-02) | Como SM, abrir una historia y agregar un criterio |
| B-03 | Baja | El anuncio para lectores de pantalla al arrastrar está en inglés y con el id interno ("Draggable item 50ba… was dropped over droppable area Hecho") | Mover una tarjeta en el tablero |
| B-04 | Baja | En ventanas de unos 800 px de ancho, el título de las historias del backlog desaparece (el panel IA y las etiquetas le quitan todo el espacio) | Achicar la ventana en el Backlog como PO |
| B-05 | Baja | La tabla accesible del burndown muestra decimales con punto y sin redondear (`19.38`) | Reportes › tabla del burndown |
| B-06 | Baja | Plural fijo: "1 historias" en Reportes y en el aviso al aceptar historias de la IA | Reportes, o aceptar 1 historia |

**Defectos u observaciones para el Módulo A (backend e IA):**

| ID | Severidad | Defecto | Evidencia |
| --- | --- | --- | --- |
| A-01 | Alta | `POST /historias/{id}/ia/estimacion` responde 502 en todas las historias probadas: `qwen2.5:3b` devuelve `justificacion` vacía en los 2 intentos | Log de la API: `Respuesta inválida del modelo (intento 2) para RespuestaEstimacion: El campo "justificacion" está vacío.` El frontend muestra el aviso correctamente |
| A-02 | Observación | En el chat, el modelo dijo "80 % de los puntos (13/21)"; el avance real es 62 %. Se podría pasar el porcentaje calculado en el prompt | Pregunta "¿Cómo va el sprint activo?" |

**Resultado:** 13 de 14 funciones pasan; la estimación con IA falla en el backend (A-01). Se encontraron 6 defectos menores del frontend (B-01 a B-06), ninguno bloquea la demo.

**Seguimiento:** B-01 a B-06 se corrigieron y se volvieron a probar en la app el mismo día ([RFC-B-02](rfc/RFC-B-02-correcciones-prueba-manual.md)). A-01 y A-02 se corrigieron en el Módulo A ([RFC-A-16](rfc/RFC-A-16-correcciones-ia-prueba-manual.md)): plantilla `estimar.v2`, justificación por defecto y porcentaje de avance calculado en el chat. Se volvieron a probar en la app el 2026-12-12 (sección 2.2): A-01 y A-02 quedan cerrados.

### 2.2 Reprueba de A-01 y A-02 en la app (2026-12-12)

Repetición de las funciones del asistente que fallaban, sobre `develop` en `98019ec` (con [RFC-A-16](rfc/RFC-A-16-correcciones-ia-prueba-manual.md)), levantado con `docker compose up -d --build` y la base recreada para tener los datos demo limpios. Modelo `qwen2.5:3b` en Ollama local. Responsable: Albert (Módulo A).

| # | Prueba | Usuario | Resultado esperado | Resultado |
| --- | --- | --- | --- | --- |
| P1 | "Sugerir estimación" en "Estimar historias con IA" | `dev@` | Puntos Fibonacci con justificación, sin error | ✅ |
| P2 | "Sugerir estimación" en "Exportar reporte de velocidad" y en "Avisar de historias bloqueadas" | `dev@` | Igual que P1 en las dos historias | ✅ |
| P3 | Aceptar una estimación | `dev@` | La historia queda con esos puntos | ✅ |
| P4 | Chat: "¿Cómo va el sprint activo?" | `dev@` | Avance de 38 % (8 de 21 puntos del Sprint 2) | ✅ |
| P5 | Generar historias con IA (regresión) | `po@` | Sugerencias con "Sugerido por IA", como antes | ✅ |

**Resultado:** 5 de 5. La estimación con IA ya no responde 502 y el chat da el porcentaje calculado por el backend. Con esto, las 14 funciones de la prueba manual de la sección 2.1 funcionan. Los tiempos de respuesta no se midieron en esta repetición; los de referencia son los de la sección 2.1 (de 12 a 19 s).

## 3. Módulo C, E2E (2026-12-11)

Las 6 pruebas de `e2e/tests/` están implementadas ([RFC-C-01](rfc/RFC-C-01-pruebas-e2e.md)). Cada prueba crea sus propios usuarios y proyecto, prepara el escenario por la API y hace la acción por la pantalla. Se ejecutan con el workflow `e2e.yml` contra Docker Compose (`db`, `api`, `web` y `ollama`).

| Ejecución | Commit | Resultado | Qué pasó |
| --- | --- | --- | --- |
| [E2E #16](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48922326688) | `0c57909` | 3 ✅ · 3 ❌ · 1 ⏸ | E2E-01, 02 y 03 fallaron por selectores ambiguos: cada historia tiene un contenedor arrastrable que también es un botón, y el error de login aparece dos veces |
| [E2E #17](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48922805168) | `ffc1d35` | 5 ✅ · 1 ❌ · 1 ⏸ | E2E-02 detectó un **defecto real**: en el backlog, un clic del mouse no abre el detalle de la historia (issue #27, Módulo B) |
| [E2E #18](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48923163698) | `dba8531` | **6 ✅ · 0 ❌ · 1 ⏸** | Todo en verde. E2E-05 (IA) se omite porque el CI no descarga el modelo de 2 GB |

| ID | Escenario | Resultado en E2E #18 |
| --- | --- | --- |
| E2E-01 | Registro, cierre de sesión, ruta protegida y contraseña incorrecta (2 pruebas) | ✅ ✅ |
| E2E-02 | Proyecto, 3 historias y estimación 3, 5 y 8 | ✅ (abría el detalle con Enter hasta que se corrigió #27 en RFC-B-03; ahora usa clic) |
| E2E-03 | Sprint: crear, planificar, iniciar, arrastrar en el Kanban hasta Hecho y cerrar | ✅ |
| E2E-04 | RN-01: no se inicia un segundo sprint activo | ✅ |
| E2E-05 | Asistente IA: generar, aceptar y ver en el backlog | ⏸ se omite sin modelo; se ejecuta en local con `docker compose up -d ollama-init` |
| E2E-06 | Permisos del Desarrollador | ✅ |

Defecto encontrado: [#27](https://github.com/AlbertFrank-commins/ScrumMate/issues/27) · `ListaBacklog.tsx` usa `PointerSensor` sin `distance`, así que el clic se toma como arrastre (el Kanban ya usa `distance: 5`). **Corregido** en [RFC-B-03](rfc/RFC-B-03-clic-en-el-backlog.md): misma distancia en el backlog y E2E-02 vuelve a usar el clic.

## 4. Ejecuciones en CI (evidencia del pipeline)

Todas las ejecuciones quedan en la pestaña **Actions** del repositorio, con sus artefactos descargables durante 30 días.

| Workflow | Cuándo corre | Qué deja como evidencia | Historial |
| --- | --- | --- | --- |
| `ci.yml` | Cada PR a `develop` o `main` | Checks `backend`, `frontend` y `docker` en el PR; resumen de cobertura en el job; artefactos `cobertura-backend`, `resultados-pruebas-backend` (TRX) y `resultados-pruebas-frontend` (JUnit). Falla si Application baja del 70 % (RFC-A-12) | [CI](https://github.com/AlbertFrank-commins/ScrumMate/actions/workflows/ci.yml) |
| `cd-staging.yml` | Cada merge a `develop` (y a mano) | Imágenes `api`, `web` y `migraciones` en GHCR con la etiqueta `sha-<commit>`; despliegue en kind y prueba de humo a `/health` | [CD staging](https://github.com/AlbertFrank-commins/ScrumMate/actions/workflows/cd-staging.yml) |
| `e2e.yml` | Cada noche, a mano y en cada release | Artefacto `reporte-e2e` (reporte HTML de Playwright con trazas de los fallos) | [E2E](https://github.com/AlbertFrank-commins/ScrumMate/actions/workflows/e2e.yml) |
| `release.yml` | Al crear un tag `vX.Y.Z` | Imágenes versionadas, despliegue demo, Playwright y GitHub Release | [Release](https://github.com/AlbertFrank-commins/ScrumMate/actions/workflows/release.yml) |
| `docs.yml` | PR que cambian documentos | Revisión de enlaces de los Markdown | [Docs](https://github.com/AlbertFrank-commins/ScrumMate/actions/workflows/docs.yml) |

Ejecuciones de referencia:

- PR #18 (`develop` → `main`, release `v0.2.0`): 6 checks en verde (CI backend, frontend y docker, Docs, CD staging publicar y desplegar).
- CD staging #12: ejecución manual sobre `develop` el 2026-12-05, en verde, con las imágenes publicadas.
- [E2E #18](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48923163698): las pruebas E2E en verde sobre `feature/modulo-c-devops`.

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
| 2026-12-11 | `2debce8` (`docs`) | Todos | [RFC-A-15](rfc/RFC-A-15-prd-changelog-informe.md) | Unit 225 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-15 § Evidencia |
| 2026-12-11 | `722d2f5` (`docs(rfc)`) | B | [RFC-B-01](rfc/RFC-B-01-frontend-modulo-b.md) | sin cambios | 88 ✅ · 0 ❌ · tipos y lint sin errores | sin cambios | RFC-B-01 § Evidencia |
| 2026-12-11 | `e5a080e` (`test(web)`) | B | [RFC-B-01](rfc/RFC-B-01-frontend-modulo-b.md) | sin cambios | Prueba manual: 13/14 funciones ✅ · 6 defectos menores (B-01 a B-06) | sin cambios | Sección 2.1 |
| 2026-12-11 | `a41f558` (`fix(web)`) | B | [RFC-B-02](rfc/RFC-B-02-correcciones-prueba-manual.md) | sin cambios | 99 ✅ · 0 ❌ (11 nuevas) · build y lint sin errores · B-01 a B-06 verificados en la app | sin cambios | RFC-B-02 § Evidencia |
| 2026-12-11 | `dba8531` (`test(e2e)`) | C | [RFC-C-01](rfc/RFC-C-01-pruebas-e2e.md) a [RFC-C-05](rfc/RFC-C-05-docker-compose-y-ci.md) | sin cambios | sin cambios | **6 ✅ · 0 ❌ · 1 ⏸** ([E2E #18](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48923163698)) | Sección 3; defecto #27 para el Módulo B |
| 2026-12-12 | `830eb44` (`fix(ia)`) | A | [RFC-A-16](rfc/RFC-A-16-correcciones-ia-prueba-manual.md) | Unit 229 ✅ (4 nuevas) · Integración 31 ✅ · 0 ❌ | 99 ✅ (código unido) | sin cambios | RFC-A-16 § Evidencia; A-01 y A-02 |
| 2026-12-12 | `87861e4` (`docs`) | Todos | [RFC-A-17](rfc/RFC-A-17-documentos-tras-integracion.md) | Unit 229 ✅ · Integración 31 ✅ · 0 ❌ | sin cambios | sin cambios | RFC-A-17 § Evidencia; línea base `v0.3.0` |
| 2026-12-12 | `9ed18e5` (`test(ia)`) | A | [RFC-A-16](rfc/RFC-A-16-correcciones-ia-prueba-manual.md) | sin cambios | sin cambios | sin cambios | Reprueba en la app: 5/5 ✅ (sección 2.2); A-01 y A-02 cerrados |
| 2026-12-12 | `5e67f79` (`fix(web)`) | B | [RFC-B-03](rfc/RFC-B-03-clic-en-el-backlog.md) | sin cambios | 100 ✅ (1 nueva) · 0 ❌ · build y lint sin errores | E2E-02 pasa a usar clic (pendiente de ejecutar en Actions) | RFC-B-03 § Evidencia; cierra #27 |
| 2026-12-12 | _este commit_ (`docs(release)`) | Todos | [RFC-A-18](rfc/RFC-A-18-cierre-version-1-0-0.md) | Unit 229 ✅ · Integración 31 ✅ · 0 ❌ | 100 ✅ · 0 ❌ · build y lint sin errores | Las corre el workflow `release` con el tag `v1.0.0` | RFC-A-18 § Evidencia; sobre `develop` en `332cfd2` |
