# RFC-A-10: Pruebas de integración contra PostgreSQL y salud de la base de datos

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, C
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-09
- **Commits:** `test(api): pruebas de integración contra PostgreSQL` (el hash queda en el PR)

## Problema

Las 175 pruebas unitarias comprueban el dominio y los casos de uso, pero nada comprobaba la API completa: rutas, JWT, ProblemDetails, EF Core con la base real, migraciones y el streaming del chat. Además, `/health/ready` solo revisaba Ollama: si PostgreSQL se caía, la API seguía diciendo que estaba lista.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| `ApiFactory` | Levanta la API real (`WebApplicationFactory<Program>`) contra un PostgreSQL 16 en Testcontainers y aplica las migraciones. |
| Variable `SCRUMMATE_TEST_DB` | Si existe, usa ese servidor en lugar de Docker: crea `scrummate_it_<guid>` y la borra al terminar. |
| `FakeLlmProvider` | Sustituye a Ollama con respuestas JSON fijas (`Fakes/Respuestas/*.json`); permite forzar respuestas inválidas. |
| `Soporte/Equipo.cs` | Clase `Escenario` que registra usuarios y monta un equipo PO + SM + Dev con proyecto, historias y sprints. |
| `PostgresHealthCheck` | `/health/ready` comprueba PostgreSQL (Unhealthy → 503) además de Ollama (Degraded → 200). |

**28 pruebas en 8 clases:**

| Clase | Qué cubre |
| --- | --- |
| Auth | Registro, login, `/auth/yo`, correo repetido (409), clave incorrecta (401), datos inválidos (400), sin token (401). |
| Proyectos | El creador queda como PO, **RN-09** (409), usuario ajeno (403), proyecto inexistente (404). |
| Backlog | **RN-02** (403), **RN-04** (409), criterios guardados, orden del backlog. |
| Sprints | **RN-01**, **RN-03**, **RN-05**, **RN-08** y **RN-06** (cierre, devolución al backlog y puntos al cierre). |
| Kanban | **RN-07** paso a paso, tablero de 4 columnas, asignar a alguien que no es miembro (409). |
| Reportes | Burndown, velocidad y resumen por estado tras terminar una historia. |
| IA | **RN-10** (sugerir no guarda, aceptar sí, no dos veces), estimación aplicada, chat SSE con `[DONE]`, respuesta inválida → 502. |
| Salud | `/health` y `/health/ready` con `postgres` y `ollama`. |

Se eliminan los dos archivos de prueba de ejemplo que no tenían pruebas reales (`AuthEndpointsTests` y `SprintsEndpointsTests` antiguos).

## Impacto en contrato de API, base de datos o prompts

- **API:** `/health/ready` incluye la dependencia `postgres` y devuelve **503** si la base no responde. El resto del contrato no cambia.
- **Base de datos:** sin cambios.
- **Prompts:** sin cambios.
- **CI (Módulo C):** el job de backend ya ejecuta `dotnet test` sobre toda la solución, así que las pruebas de integración corren en GitHub Actions con Testcontainers (Docker viene en `ubuntu-latest`). Tardan unos 20 s más.

## Alternativas

- Base en memoria (`UseInMemoryDatabase`): no valida índices únicos (RN-01), migraciones ni tipos de PostgreSQL.
- SQLite: mismo problema y otro dialecto SQL.
- Llamar a Ollama real en las pruebas: lento, no determinista y no está disponible en CI.

## Cómo ejecutarlas

```bash
# Con Docker encendido (igual que en CI)
dotnet test backend/tests/ScrumMate.IntegrationTests

# Sin Docker, contra un PostgreSQL propio (el usuario necesita permiso CREATEDB)
SCRUMMATE_TEST_DB="Host=localhost;Port=5432;Username=scrummate;Password=scrummate;Database=postgres" dotnet test backend/tests/ScrumMate.IntegrationTests
```

En PowerShell: `$env:SCRUMMATE_TEST_DB="Host=...;Database=postgres"` antes de `dotnet test`.

## Evidencia de pruebas

Ejecutado el 2026-12-09 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 175 | 175 | 0 | 0 |
| ScrumMate.IntegrationTests | 28 | 28 | 0 | 0 |

**Verificación manual:** con PostgreSQL apagado, `/health/ready` devuelve 503 con `postgres: Unhealthy` y `ollama: Degraded`; `/health` sigue en 200. Al terminar las pruebas no queda ninguna base `scrummate_it_*`. `dotnet format --verify-no-changes` sin cambios.

**Defectos encontrados y corregidos antes de integrar:** ninguno en la API. Los tres fallos de la primera ejecución eran de las propias pruebas (el detalle de historia viene dentro de `historia`; el SSE escapa los acentos como JSON).

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
