# RFC-C-03: Resultados de pruebas como artefacto y cobertura mínima en el CI

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C (workflows), A y B (sus pruebas quedan registradas)
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-10
- **Commits:** `2405272` ci: guardar los resultados de las pruebas como archivos descargables · `0c57909` ci: hacer fallar el PR si la cobertura de Application baja del 70 % (RFC-A-12)

## Problema

El requisito de **log de pruebas** estaba en estado parcial: el CI ejecutaba las pruebas pero no guardaba sus resultados, así que la evidencia de cada ejecución se perdía. Además, el mínimo de cobertura del 70 % de Application (RFC-A-12) no se comprobaba en el CI.

> El campo RFC de la plantilla de PR lo agregó el Módulo A en RFC-A-14; el cambio equivalente de este RFC (`6928836`) quedó reemplazado por esa versión al integrar `develop`.

## Propuesta

| Archivo | Cambio |
| --- | --- |
| `ci.yml` › backend | `dotnet test --logger trx` y artefacto `resultados-pruebas-backend` (30 días) |
| `ci.yml` › frontend | `vitest --reporter=junit` y artefacto `resultados-pruebas-frontend` (30 días) |
| `e2e.yml` | Artefacto `reporte-e2e` con el reporte HTML de Playwright y los logs de la API si algo falla |
| `ci.yml` › backend | Paso `Comprobar cobertura mínima`: `verificar_cobertura.py` hace fallar el PR si Application baja del 70 % (propuesta de RFC-A-12) |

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
