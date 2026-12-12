# Informe final de gestión de configuración

**Responsable:** Todos · **Borrador:** Albert (2026-12-11) · **Cerrado:** 2026-12-12, con la línea base `v1.0.0` · **Revisan:** Eliana y Ezequiel (gestión de configuración)

> Estado a 2026-12-12, sobre la rama `release/1.0.0` (desde `develop` en `332cfd2`). Este informe entra en `main` con la versión `v1.0.0`.

## 1. Resumen

ScrumMate se gestionó con Git y GitHub desde el primer commit (2026-11-26) hasta la entrega final: 61 commits de trabajo y 32 merges en `develop`, 4 versiones (`v0.1.0`, `v0.2.0`, `v0.3.0` y `v1.0.0`), 26 RFC y 7 ADR. Desde el commit 12 cada cambio entró por Pull Request con su RFC y su fila en el log de pruebas. Los tres módulos están integrados y probados (backend 229 + 31, frontend 100, E2E 6 ✅); la corrección de la IA se volvió a probar en la app (5 de 5) y el defecto #27 que encontraron las E2E se corrigió (RFC-B-03). La versión final es la línea base LB-3 `v1.0.0`, con los RFC abiertos votados en RFC-A-18 y sin defectos abiertos.

## 2. Identificación de la configuración

Los 21 elementos de configuración (11 documentos, 6 de código y 4 de infraestructura), su responsable y la línea base que los congela están definidos en [11-lineas-base.md](11-lineas-base.md), sección 2.

| Tipo | Elementos | Estado a 2026-12-12 |
| --- | --- | --- |
| Documentos (CI-DOC-01 a 11) | PRD, historias, reglas, especificación, BD, navegación, UI/UX, ADR, planes y guía | Completos |
| Código (CI-COD-01 a 06) | Backend, migraciones, prompts, frontend, pruebas unitarias/integración, E2E | Completos; #27 corregido (`5e67f79`, RFC-B-03) |
| Infraestructura (CI-INF-01 a 04) | Docker, k8s, pipelines, configuración del repositorio | Completos: imagen de migraciones, Jobs, despliegue en kind y release automatizado |

No son elementos de configuración `bin/`, `obj/`, `node_modules/`, `dist/`, `.env`, los reportes y las imágenes Docker: se generan a partir de los anteriores.

## 3. Control de versiones y ramas

Estrategia: Git Flow simplificado ([ADR-003](adr/ADR-003-git-flow.md)).

| Rama | Uso real |
| --- | --- |
| `main` | Recibe las líneas base por PR: #17 → `v0.1.0`, #18 → `v0.2.0`, #30 → `v0.3.0` (desde `develop`) y el PR de `release/1.0.0` → `v1.0.0` |
| `develop` | Integración de los tres módulos; 32 merges |
| `feature/modulo-a-backend` y `fix/27-clic-backlog` | Albert, 27 commits (incluye la corrección de #27 en apoyo al Módulo B) |
| `feature/modulo-b-frontend` | Eliana, 6 commits |
| `feature/modulo-c-devops` | Ezequiel, 28 commits |
| `release/1.0.0` | Cierre de la entrega: documentos de la versión final, PR a `main` y tag `v1.0.0`; después `main` vuelve a `develop` |

**Convenciones aplicadas:** Conventional Commits en todos los commits (19 `docs`, 14 `feat`, 8 `test`, 7 `ci`, 6 `chore`, 5 `fix`, 1 `style`), SemVer en los tags y "Create a merge commit" en los PR para conservar cada commit con su autor.

**Incidentes y cómo se resolvieron:**
- 2026-11-28: el PR #3 se fusionó directo en `main` (`073c3ce`) en lugar de pasar por `develop`. GitHub generó la reversión `612b6aa` en la rama `revert-3-feature/modulo-a-backend`, que no se fusionó. Acción: protección de `main` y `develop` (retrospectiva del Sprint 0).
- 2026-12-12: al integrar los Módulos B y C hubo 2 conflictos, ambos en documentos compartidos (`docs/12-log-pruebas.md` y `docs/rfc/README.md`), porque los dos agregaron filas en el mismo lugar. Se resolvieron conservando las filas de los dos (`795826b`) y se verificaron con todas las pruebas antes del merge.
- La historia publicada no se reescribió nunca (sin `push --force`). La evidencia que faltaba en commits viejos (RFC, ADR, pruebas) se agregó después en commits nuevos que los enlazan por su hash (`fb4d540`, `7337db3`).

## 4. Control de cambios

Cada cambio sigue el mismo circuito: rama del módulo → commit con `Refs: RFC-X-NN` → RFC en `docs/rfc/` con evidencia y votación → fila en `docs/12-log-pruebas.md` → PR a `develop` con los checks en verde → merge. Desde `7337db3` y `6928836` la plantilla de PR lo pide.

| Módulo | RFC | Estado |
| --- | --- | --- |
| A · Backend, BD e IA | RFC-A-01 a A-18 | A-01 a A-09 retroactivos; A-10 a A-15 integrados; A-16 a A-18 integrados con voto final en RFC-A-18 |
| B · Frontend | RFC-B-01 a B-03 | Integrados con voto final en RFC-A-18 (B-03 es la corrección de #27) |
| C · DevOps | RFC-C-01 a C-05 | C-05 aprobado (retroactivo); C-01 a C-04 integrados con voto final en RFC-A-18 |

Los RFC que seguían abiertos se votan juntos en [RFC-A-18](rfc/RFC-A-18-cierre-version-1-0-0.md): cada integrante marca su casilla al aprobar el PR de `release/1.0.0`.

## 5. Líneas base y releases

| Fecha | Línea base | Tag | Commit | Contenido |
| --- | --- | --- | --- | --- |
| 2026-12-05 | LB-2 Desarrollo | `v0.1.0` | `25ada9a` (PR #17) | Backend completo, Docker y CI/CD de los Sprints 0 a 2 |
| 2026-12-05 | LB-2 Desarrollo | `v0.2.0` | `ec8a8bc` (PR #18) | Frontend completo y asistente de IA |
| 2026-12-12 | LB-2 Desarrollo | `v0.3.0` | `5f146c3` (PR #30) | Integración de los tres módulos: pruebas de integración, datos demo, E2E, kind, release automatizado y correcciones de la prueba manual |
| 2026-12-12 | LB-3 Producto | `v1.0.0` | Merge del PR de `release/1.0.0` | Versión final: corrección de #27, reprueba de la IA, documentos cerrados y acta del Sprint 4 sobre todo lo de `v0.3.0` |

Las líneas base de documentos `lb-0-funcional` y `lb-1-diseno` no se etiquetaron: sus documentos quedan congelados dentro de `v1.0.0`. El registro completo está en [11-lineas-base.md](11-lineas-base.md), sección 6, y el detalle de cada versión en [CHANGELOG.md](../CHANGELOG.md).

## 6. Integración y entrega continua

| Workflow | Cuándo corre | Qué hace | Estado |
| --- | --- | --- | --- |
| `ci` | Cada PR a `develop` o `main` | Formato, lint, build, pruebas unitarias y de integración, cobertura (falla bajo el 70 %), artefactos TRX y JUnit, build de Docker | Funciona |
| `cd-staging` | Cada merge a `develop` y a mano | Publica `api`, `web` y `migraciones` en GHCR, despliega en kind y hace una prueba de humo a `/health` | Funciona |
| `e2e` | Cada noche, a mano y en cada release | Playwright E2E-01 a E2E-06 contra Docker Compose; reporte HTML como artefacto | Funciona: 6 ✅, E2E-05 se omite sin modelo |
| `release` | Tag `vX.Y.Z` | Imágenes versionadas, despliegue demo en kind, Playwright y GitHub Release | Se disparó con `v0.3.0`; **confirmar en Actions** que terminó en verde y enlazar la ejecución |
| `docs` | PR que cambia `docs/` o el README | Comprueba los enlaces con lychee | Funciona |

Los enlaces a las ejecuciones de referencia de cada workflow están en [12-log-pruebas.md](12-log-pruebas.md), secciones 3 y 4.

## 7. Evidencias de pruebas

| Capa | Pruebas | Resultado | Dónde |
| --- | --- | --- | --- |
| Backend unitarias | 229 | 229 aprobadas | `docs/12-log-pruebas.md`, RFC-A-12 y RFC-A-16 |
| Backend integración | 31 | 31 aprobadas | RFC-A-10 y RFC-A-11 |
| Cobertura Application | 88,9 % (95,9 % con integración) | Mínimo 70 %, comprobado en el CI | RFC-A-12 y RFC-C-03 |
| Frontend | 100 en 25 archivos | 100 aprobadas | RFC-B-02 y RFC-B-03 |
| Prueba manual con usuarios demo | 14 funciones | 14 correctas (A-01 corregido y vuelto a probar, sección 2.2) | `docs/12-log-pruebas.md`, sección 2.1 |
| E2E | 6 escenarios (7 pruebas) | 6 ✅ · 1 ⏸ (IA sin modelo en CI) | `docs/12-log-pruebas.md`, sección 3 |

El log registra la reejecución de las pruebas sobre cada commit del Módulo A y una fila por cada cambio nuevo de los tres módulos: ningún commit publicado tiene pruebas fallidas.

## 8. Auditoría de configuración

Lista de comprobación para aprobar `v1.0.0` (auditoría funcional y física):

| Comprobación | Estado a 2026-12-12 |
| --- | --- |
| Los 7 módulos del MVP funcionan con Docker Compose | Cumple (prueba manual de las 14 funciones y reprueba de la IA, secciones 2.1 y 2.2 del log) |
| La versión se despliega en Kubernetes (kind) | Cumple (`cd-staging` y `release`) |
| Todas las pruebas, incluidas E2E, en verde | Cumple (E2E-05 se ejecuta en local) |
| Todos los elementos de configuración existen y no tienen `TODO` | Cumple |
| Cada cambio tiene PR, RFC y fila en el log | Cumple desde el commit 12; los anteriores tienen RFC retroactivos |
| `CHANGELOG.md` actualizado | Cumple: `[0.1.0]` a `[1.0.0]` |
| Defectos abiertos | Ninguno (#27 corregido en RFC-B-03) |
| RFC abiertos votados | Cumple al aprobar el PR de `release/1.0.0` (RFC-A-18) |
| Tag `v1.0.0` sobre `main` con su GitHub Release y evidencias | Se crea al fusionar el PR; el workflow `release` corre las E2E y publica el Release |

## 9. Lecciones aprendidas

- **Proteger las ramas desde el día uno:** el PR #3 entró directo a `main` el 2026-11-28 porque las ramas aún no estaban protegidas, y varios PR se fusionaron sin aprobación registrada (actas de los Sprints 0 a 3).
- **Integrar pronto:** el frontend no llegó a `develop` en el Sprint 1 y el trabajo del Módulo C pasó varios días en su rama sin PR (actas de los Sprints 1 y 3). Eso retrasó las E2E, que dependían del frontend, y concentró los conflictos al final.
- **RFC antes, no después:** los RFC retroactivos fueron posibles, pero cuestan más que escribirlos con el cambio. Desde el commit 12 se escribieron juntos.
- **No reescribir historia:** enlazar por hash los commits viejos dejó la evidencia completa sin romper los tags ni las copias locales.
- **Probar contra la base y la app reales:** las pruebas de integración con PostgreSQL validan índices y migraciones; la prueba manual con usuarios demo encontró A-01 (la plantilla mostraba una justificación vacía que el modelo copiaba), y las E2E encontraron #27. Ninguno lo detectaban las pruebas unitarias.
- **Los documentos compartidos generan conflictos:** el log de pruebas y el índice de RFC los editan los tres; agregar filas siempre al final de su sección reduce los choques.
- **La IA en CPU es lenta:** de 12 a 19 s en la prueba manual y de 20 a 60 s en equipos más lentos (acta del Sprint 3); para la demo hay que tener el modelo descargado y caliente.

## 10. Cierre de la versión v1.0.0

Pasos para publicar la línea base LB-3, en este orden:

1. PR de `release/1.0.0` a `main` con el CI en verde; Eliana y Ezequiel lo aprueban y marcan su voto en RFC-A-18.
2. Merge con "Create a merge commit" y tag anotado `v1.0.0` sobre ese merge.
3. Comprobar en Actions que `release` termina en verde (imágenes `:1.0.0`, demo en kind, E2E y GitHub Release) y enlazar la ejecución en `docs/12-log-pruebas.md`, sección 4. Lo mismo para la ejecución de `v0.3.0`, que no se confirmó.
4. Fusionar `main` en `develop` para que las dos ramas queden iguales.
5. Ensayo de la demo con el modelo ya descargado y caliente (`docs/sprints/sprint-4.md`).

Después de estos pasos no queda nada abierto en la gestión de configuración: los cambios posteriores siguen el circuito de la sección 4 y saldrían como `v1.0.1` o `v1.1.0`.
