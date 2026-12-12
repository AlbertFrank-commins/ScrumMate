# RFC-A-15: Borradores del PRD, historial de versiones e informe final de gestión de configuración

- **Autor:** Albert (Módulo A), para todo el equipo
- **Módulos afectados:** A, B, C
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-11
- **Commits:** `docs: PRD, historial de versiones e informe final de gestión de configuración` (el hash queda en el PR)

## Problema

La Semana 4 pide historial de versiones e informe final de gestión de configuración, y ninguno de los dos existía. El PRD (`docs/01-prd.md`), responsabilidad de los tres, seguía entero en `TODO`.

## Propuesta

| Archivo | Contenido |
| --- | --- |
| `docs/01-prd.md` | Visión, problema, usuarios y roles, alcance del MVP con el estado de cada módulo, fuera de alcance y 7 métricas de éxito con cómo se mide cada una |
| `CHANGELOG.md` (nuevo, raíz) | Formato Keep a Changelog: `v0.1.0` y `v0.2.0` con cada cambio enlazado a su commit, PR y RFC, y la sección "Sin publicar" con lo que va a `v1.0.0` |
| `docs/13-informe-gestion-configuracion.md` (nuevo) | Identificación, ramas, control de cambios, líneas base, CI/CD, evidencias de pruebas, auditoría para `v1.0.0`, lecciones aprendidas y pendientes |

Son **borradores**: Albert los arma con lo que está en el repositorio, y Eliana y Ezequiel los revisan en este PR. Las partes que dependen del Módulo C (despliegue, E2E, evidencia de workflows, `v1.0.0`) quedan marcadas **Por completar**.

Todas las cifras salen de Git: 33 commits de trabajo (21 A, 10 C, 2 B), 19 merges en `develop`, tags `v0.1.0` (`25ada9a`) y `v0.2.0` (`ec8a8bc`), y los tipos de Conventional Commits.

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo documentación.

## Alternativas

- **Historial solo en GitHub Releases:** las notas automáticas listan PR pero no explican los cambios, y no quedan versionadas en el repositorio.
- **Informe fuera del repositorio (Word):** se desactualiza; en `/docs` cambia por PR junto con lo que describe.

## Evidencia de pruebas

Ejecutado el 2026-12-11 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 225 | 225 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

**Verificación manual:**
- Cada hash, tag, número de PR y trigger de workflow citado se comprobó con `git log`, `git tag` y los archivos de `.github/workflows/`.
- Los enlaces relativos nuevos existen; no queda ningún `TODO` en el PRD.

**Defectos encontrados:** ninguno.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC, después de revisar los tres borradores._
