# RFC-A-14: ADR del Módulo A y campo RFC en la plantilla de PR

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B, C (la plantilla de PR la usan los tres)
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-11
- **Commits:** `docs(adr): decisiones de arquitectura del Módulo A y plantilla de PR` (el hash queda en el PR)

## Problema

- ADR-001 (PostgreSQL), ADR-002 (Ollama local) y ADR-004 (Clean Architecture) estaban en `TODO` con estado "Propuesto", aunque las tres decisiones se tomaron en la propuesta del proyecto y están aplicadas desde el primer commit.
- La plantilla de PR no pedía el RFC ni la fila en el log de pruebas, que son reglas del equipo desde el commit 12.
- Dos textos habían quedado viejos: el log de pruebas decía que quedaban 2 pruebas pendientes, y el README tenía la sección "Pendientes de esqueleto".

## Propuesta

| Archivo | Cambio |
| --- | --- |
| `docs/adr/ADR-001-postgresql.md` | Contexto, decisión (con las capacidades de PostgreSQL que se usan), 4 alternativas, consecuencias y los 6 commits donde se aplicó |
| `docs/adr/ADR-002-ollama-local.md` | Contexto, decisión (Ollama + `qwen2.5:3b`, `ILlmProvider`, `FakeLlmProvider`, prompts versionados, RN-10), 5 alternativas, consecuencias y 4 commits |
| `docs/adr/ADR-004-clean-architecture.md` | Contexto, los 4 proyectos y sus dependencias, patrones, 3 alternativas, consecuencias y 5 entradas de commits |
| `.github/pull_request_template.md` | Sección nueva "RFC y evidencia de pruebas": enlace al RFC, casillas para el índice de RFC, el log de pruebas y el ADR, y una tabla de resultados |
| `docs/12-log-pruebas.md` | La nota de las 2 pendientes ahora dice que se reemplazaron por 28 pruebas reales en el commit 13 |
| `README.md` | "Pendientes de esqueleto" pasa a "Pendientes conocidos" con lo que de verdad falta (lint del frontend y E2E) |

**Los ADR son retroactivos y no tocan la historia de Git.** Cada uno lleva la fecha real de la decisión (2026-11-21, la propuesta), la fecha en que se documentó y una tabla "Dónde se aplicó" con los hashes de los commits que la implementan. Así cada decisión queda enlazada con su código sin reescribir commits ya publicados (sin `push --force`).

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo documentación y la plantilla de PR. Desde este PR, cada PR nuevo de los tres módulos muestra la sección de RFC y evidencia.

## Alternativas

- **Reescribir los commits viejos para incluir los ADR** (`rebase -i` + `push --force`): cambia los hashes que citan los PR, los tags `v0.1.0` y `v0.2.0` y los RFC, y rompe las copias locales del equipo. Descartado.
- **Una casilla de verificación obligatoria por Action** (por ejemplo, que falle el PR sin RFC): más estricto, pero lo decide el Módulo C; la plantilla es el primer paso.

## Evidencia de pruebas

Ejecutado el 2026-12-11 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 225 | 225 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

**Verificación manual:**
- Cada commit citado en los ADR se comprobó con `git show --stat`: contiene lo que dice la tabla.
- Los 6 enlaces relativos de los ADR (`../05-base-de-datos.md`, `../rfc/…`) existen.
- No queda ningún `TODO` en ADR-001, 002 y 004.

**Defectos encontrados:** ninguno.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
