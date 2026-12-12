# RFC-A-18: Cierre de la versión v1.0.0

- **Autor:** Albert (Módulo A), para todo el equipo
- **Módulos afectados:** A, B, C
- **Estado:** En votación (se aprueba con el PR de `release/1.0.0` a `main`)
- **Fecha del cambio:** 2026-12-12
- **Commits:** `docs(release): cerrar la documentación de la versión 1.0.0` (el hash queda en el PR)

## Problema

Con #27 corregido (PR #33) ya no quedan defectos abiertos, pero la entrega final no estaba cerrada: el historial seguía con la sección "Sin publicar", la línea base LB-3 y el informe final estaban marcados "Por completar", faltaba el acta del Sprint 4 y nueve RFC integrados en `develop` seguían "En discusión" o "En votación".

## Propuesta

Crear la rama `release/1.0.0` desde `develop` (`332cfd2`), cerrar en ella los documentos y publicarla en `main` como línea base LB-3 con el tag `v1.0.0`.

| Documento | Cambio |
| --- | --- |
| `CHANGELOG.md` | "Sin publicar" pasa a `[1.0.0] — 2026-12-12` con la corrección de #27, la reprueba de la IA y los documentos cerrados; enlace de comparación `v0.3.0...v1.0.0` |
| `docs/11-lineas-base.md` § 6 | Fila de LB-3 Producto con `v1.0.0`, su contenido, quién aprueba y las RFC incluidas |
| `docs/13-informe-gestion-configuracion.md` | Cifras finales (61 commits, 32 merges, 4 versiones, 26 RFC), estado de los RFC, LB-3 en la tabla de líneas base, auditoría al día y pasos de cierre de `v1.0.0` |
| `docs/sprints/sprint-4.md` | Acta nueva del Sprint 4: planificación, resultado, pruebas al cierre y retrospectiva |
| `docs/rfc/README.md` y los RFC abiertos | Estado "Integrado en `develop`; voto final en RFC-A-18" y hashes de RFC-A-17 y RFC-B-03 |
| `docs/12-log-pruebas.md` § 5 | Hash de la corrección de #27 y fila de este cambio |

## Votación final de los RFC abiertos

Cada integrante marca su casilla al aprobar el PR de `release/1.0.0`. El PR no se fusiona hasta que los tres hayan votado.

| RFC | Cambio | Albert | Eliana | Ezequiel |
| --- | --- | --- | --- | --- |
| RFC-A-16 | Correcciones de la IA (A-01 y A-02) | [x] | [ ] | [ ] |
| RFC-A-17 | Documentos tras la integración de v0.3.0 | [x] | [ ] | [ ] |
| RFC-A-18 | Este cierre de v1.0.0 | [x] | [ ] | [ ] |
| RFC-B-01 | Frontend completo del Módulo B | [x] | [ ] | [ ] |
| RFC-B-02 | Correcciones del frontend (B-01 a B-06) | [x] | [ ] | [ ] |
| RFC-B-03 | Un clic en el backlog abre la historia (#27) | [x] | [ ] | [ ] |
| RFC-C-01 | Pruebas E2E con Playwright | [x] | [ ] | [ ] |
| RFC-C-02 | Despliegue en kind, Job de migraciones y release | [x] | [ ] | [ ] |
| RFC-C-03 | Resultados de pruebas y cobertura mínima en el CI | [x] | [ ] | [ ] |
| RFC-C-04 | Documentación del Módulo C y actas | [x] | [ ] | [ ] |

Con los tres votos, cada RFC de la tabla pasa a **Aprobado** y queda congelado en `v1.0.0`.

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo documentación. El código de `v1.0.0` es el de `develop` en `332cfd2`.

## Alternativas

- **Etiquetar `v1.0.0` directamente desde `develop`:** el plan de líneas base y ADR-003 piden una rama `release/*` para cerrar la versión sin bloquear `develop`.
- **Un PR por RFC para votarlos:** nueve PR que solo cambian una línea; la votación conjunta en el PR de la versión deja el mismo registro con menos ruido.

## Evidencia de pruebas

Ejecutado el 2026-12-12 sobre `develop` en `332cfd2` (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 229 | 229 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |
| Frontend (Vitest, 25 archivos) | 100 | 100 | 0 | 0 |
| Frontend build y lint | — | Sin errores | — | — |

Las E2E las ejecuta el workflow `release` al crear el tag `v1.0.0`; la última ejecución en el CI fue 6 ✅ · 1 ⏸ ([E2E #18](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48923163698)).
