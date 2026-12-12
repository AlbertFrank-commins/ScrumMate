# Informe final de gestión de configuración

**Responsable:** Todos · **Borrador:** Albert (2026-12-11) · **Revisan:** Eliana y Ezequiel (gestión de configuración)

> Estado a 2026-12-11, sobre `develop` en `7337db3`. Las secciones marcadas **Por completar** se cierran al crear la línea base `v1.0.0`.

## 1. Resumen

ScrumMate se gestionó con Git y GitHub desde el primer commit (2026-11-26): 33 commits de trabajo y 19 merges en `develop`, 2 líneas base publicadas (`v0.1.0` y `v0.2.0`) y 15 RFC. Todo cambio del Módulo A entró por Pull Request con su RFC y su fila en el log de pruebas. Para la entrega final faltan las pruebas E2E, el despliegue en Kubernetes, los RFC del Módulo C y la línea base `v1.0.0`.

## 2. Identificación de la configuración

Los 21 elementos de configuración (11 documentos, 6 de código y 4 de infraestructura), su responsable y la línea base que los congela están definidos en [11-lineas-base.md](11-lineas-base.md), sección 2.

| Tipo | Elementos | Estado a 2026-12-11 |
| --- | --- | --- |
| Documentos (CI-DOC-01 a 11) | PRD, historias, reglas, especificación, BD, navegación, UI/UX, ADR, planes y guía | Completos salvo el plan de implementación (09), la sección kind de la guía (10) y ADR-006 y 007 |
| Código (CI-COD-01 a 06) | Backend, migraciones, prompts, frontend, pruebas unitarias/integración, E2E | Completos salvo E2E (`test.fixme`) |
| Infraestructura (CI-INF-01 a 04) | Docker, k8s, pipelines, configuración del repositorio | Completos salvo el despliegue en kind y `release.yml` |

No son elementos de configuración `bin/`, `obj/`, `node_modules/`, `dist/`, `.env`, los reportes y las imágenes Docker: se generan a partir de los anteriores.

## 3. Control de versiones y ramas

Estrategia: Git Flow simplificado ([ADR-003](adr/ADR-003-git-flow.md)).

| Rama | Uso real |
| --- | --- |
| `main` | Recibe las líneas base por PR desde `develop` (#17 → `v0.1.0`, #18 → `v0.2.0`) |
| `develop` | Integración de los tres módulos; 19 merges |
| `feature/modulo-a-backend` | Albert, 21 commits |
| `feature/modulo-b-frontend` | Eliana, 2 commits (frontend completo en `ad87b66`) |
| `feature/modulo-c-devops` | Ezequiel, 10 commits |
| `release/*` | **No se usó todavía**; se usará para `release/1.0.0` |

**Convenciones aplicadas:** Conventional Commits en todos los commits (12 `feat`, 8 `docs`, 4 `chore`, 3 `ci`, 2 `test`, 2 `fix`, 1 `style`), SemVer en los tags y "Create a merge commit" en los PR para conservar cada commit con su autor.

**Incidentes:**
- 2026-11-28: el PR #3 se fusionó directo en `main` (`073c3ce`) en lugar de pasar por `develop`. GitHub generó la reversión `612b6aa` en la rama `revert-3-feature/modulo-a-backend`, que no se fusionó. Acción: protección de `main` y `develop` (retrospectiva del Sprint 0).
- La historia publicada no se reescribió nunca (sin `push --force`). La evidencia que faltaba en commits viejos (RFC, ADR, pruebas) se agregó después en commits nuevos que los enlazan por su hash (`fb4d540`, `7337db3`).

## 4. Control de cambios

Cada cambio sigue el mismo circuito: rama del módulo → commit con `Refs: RFC-X-NN` → RFC en `docs/rfc/` con evidencia y votación → fila en `docs/12-log-pruebas.md` → PR a `develop` con aprobación → merge.

| Módulo | RFC | Estado |
| --- | --- | --- |
| A · Backend, BD e IA | RFC-A-01 a A-14 | A-01 a A-09 retroactivos; A-10 a A-14 escritos con su cambio |
| B · Frontend | RFC-B-01 | En discusión |
| C · DevOps | — | **Por completar:** RFC-C retroactivos (Docker, CI, CD, k8s, E2E) |

Desde `7337db3` la plantilla de PR pide el RFC, la fila del log y el ADR si hay una decisión de arquitectura.

## 5. Líneas base y releases

| Fecha | Línea base | Tag | Commit | Contenido |
| --- | --- | --- | --- | --- |
| 2026-12-05 | LB-2 Desarrollo | `v0.1.0` | `25ada9a` (PR #17) | Backend completo, Docker y CI/CD de los Sprints 0 a 2 |
| 2026-12-05 | LB-2 Desarrollo | `v0.2.0` | `ec8a8bc` (PR #18) | Frontend completo y asistente de IA |
| **Por completar** | LB-3 Producto | `v1.0.0` | — | Versión final desplegada en Kubernetes con toda la documentación |

Las líneas base de documentos `lb-0-funcional` y `lb-1-diseno` no se etiquetaron: sus documentos quedan congelados dentro de `v1.0.0`. El detalle de cada versión está en [CHANGELOG.md](../CHANGELOG.md).

## 6. Integración y entrega continua

| Workflow | Cuándo corre | Qué hace | Estado |
| --- | --- | --- | --- |
| `ci` | Cada PR a `develop` o `main` | Formato, lint, build, pruebas unitarias y de integración, cobertura, build de Docker | Funciona |
| `cd-staging` | Push a `develop` | Publica las imágenes en GHCR | Publica; el despliegue en kind es un TODO |
| `e2e` | Manual y cada día a las 06:00 UTC | Playwright E2E-01 a E2E-06 | Corre, pero las 6 pruebas están en `test.fixme` |
| `release` | Tag `v*` | Crea el GitHub Release con notas automáticas | Incompleto: faltan imágenes versionadas, despliegue y E2E |
| `docs` | PR que cambia `docs/` o el README | Comprueba los enlaces con lychee | Funciona |

**Por completar (Módulo C):** enlaces a ejecuciones en verde de cada workflow como evidencia.

## 7. Evidencias de pruebas

| Capa | Pruebas | Resultado | Dónde |
| --- | --- | --- | --- |
| Backend unitarias | 225 | 225 aprobadas | `docs/12-log-pruebas.md` y RFC-A-12 |
| Backend integración | 31 | 31 aprobadas | RFC-A-10 y RFC-A-11 |
| Cobertura Application | 88,9 % (95,9 % con integración) | Mínimo 70 % | RFC-A-12 |
| Frontend | 88 en 22 archivos | 88 aprobadas | `docs/12-log-pruebas.md` |
| E2E | 6 | **Sin ejecutar** (`test.fixme`) | Módulo C |

El log registra la reejecución de las pruebas sobre cada commit del Módulo A: ningún commit publicado tiene pruebas fallidas.

## 8. Auditoría de configuración

Lista de comprobación para aprobar `v1.0.0` (auditoría funcional y física):

| Comprobación | Estado a 2026-12-11 |
| --- | --- |
| Los 7 módulos del MVP funcionan con Docker Compose | Cumple |
| La versión se despliega en Kubernetes (kind) | Falta |
| Todas las pruebas, incluidas E2E, en verde en `main` | Falta (E2E) |
| Todos los elementos de configuración existen y no tienen `TODO` | Falta: docs 09 y 10 (kind), ADR-006 y 007 |
| Cada cambio tiene PR, RFC y fila en el log | Cumple en A; falta C; B en discusión |
| `CHANGELOG.md` actualizado | Cumple (este commit) |
| Tag `v1.0.0` sobre `main` con su GitHub Release y evidencias adjuntas | Falta |

## 9. Lecciones aprendidas

- **Proteger las ramas desde el día uno:** el PR #3 entró directo a `main` el 2026-11-28 porque las ramas aún no estaban protegidas.
- **RFC antes, no después:** los RFC retroactivos del Módulo A fueron posibles, pero cuestan más que escribirlos con el cambio. Desde el commit 13 se escribieron juntos.
- **No reescribir historia:** enlazar por hash los commits viejos dejó la evidencia completa sin romper los tags ni las copias locales.
- **Probar contra la base real:** las pruebas de integración con PostgreSQL validan índices y migraciones que una base en memoria no detecta, y al documentar las migraciones apareció un hueco de despliegue (Kubernetes arranca en `Production` sin aplicarlas).
- **Por completar:** lecciones de los Módulos B y C.

## 10. Pendientes para cerrar la gestión de configuración

1. RFC-C retroactivos y aprobación de RFC-B-01.
2. E2E reales, despliegue en kind y `release.yml` completo.
3. Docs 09 y 10 (kind), ADR-006 y 007, evidencia de los workflows.
4. Rama `release/1.0.0`, PR a `main`, tag `v1.0.0` y GitHub Release con las evidencias.
5. Completar las secciones marcadas **Por completar** de este informe.
