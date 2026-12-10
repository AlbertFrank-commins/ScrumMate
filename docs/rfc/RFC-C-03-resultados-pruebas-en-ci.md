# RFC-C-03: Resultados de pruebas como artefacto en el CI y campo RFC en la plantilla de PR

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C (workflows), A y B (sus pruebas quedan registradas)
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-10
- **Commits:** `ci: guardar los resultados de las pruebas como artefacto` y `chore(ci): campo RFC y log de pruebas en la plantilla de PR` (los hashes quedan en el PR)

## Problema

El requisito de **log de pruebas** estaba en estado parcial: el CI ejecutaba las pruebas pero no guardaba sus resultados, así que la evidencia de cada ejecución se perdía. Además, la plantilla de PR no recordaba las dos reglas nuevas del equipo: un RFC por cambio y una fila en el log de pruebas.

## Propuesta

| Archivo | Cambio |
| --- | --- |
| `ci.yml` › backend | `dotnet test --logger trx` y artefacto `resultados-pruebas-backend` (30 días) |
| `ci.yml` › frontend | `vitest --reporter=junit` y artefacto `resultados-pruebas-frontend` (30 días) |
| `e2e.yml` | Artefacto `reporte-e2e` con el reporte HTML de Playwright y los logs de la API si algo falla |
| `pull_request_template.md` | Línea `RFC:` y dos casillas en la Definición de Hecho: RFC del cambio y fila en `docs/12-log-pruebas.md` |

Los artefactos se publican **aunque las pruebas fallen** (`if: always()`), para poder ver qué falló.

## Impacto en contrato de API, base de datos o prompts

- **API / Base de datos / Prompts:** Ninguno.

## Alternativas

- **Una acción de terceros que comente los resultados en el PR:** necesita permisos de escritura extra; los artefactos bastan para la evidencia.
- **Guardar los resultados en el repositorio:** llenaría el historial de archivos generados.

## Evidencia de pruebas

La primera ejecución del CI de este PR deja los dos artefactos descargables en la pestaña Actions (ver `docs/12-log-pruebas.md`, sección 5).

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [x] Ezequiel
