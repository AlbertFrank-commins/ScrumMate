# RFC-A-11: Datos de demostración (DbSeeder)

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B, C
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-10
- **Commits:** `feat(api): datos de demostración` (el hash queda en el PR)

## Problema

Al levantar el proyecto con `docker compose up`, la base está vacía: para ver el tablero, el burndown o la velocidad hay que registrar usuarios, crear un proyecto, historias y sprints a mano. Eso alarga la demo, las pruebas manuales del frontend (Módulo B) y las E2E (Módulo C). `DbSeeder` existía como esqueleto con `NotImplementedException`.

## Propuesta

`DbSeeder.SembrarAsync()` crea, en una sola transacción:

| Dato | Contenido |
| --- | --- |
| Usuarios | `po@`, `sm@` y `dev@demo.scrummate.local`, contraseña `Demo1234` (hash BCrypt). |
| Proyecto | **ScrumMate (demo)** con los tres como PO, SM y Desarrollador. |
| Épicas | Autenticación y equipo · Tablero y reportes · Asistente de IA. |
| Historias | 11, con descripción, prioridad, criterios de aceptación y asignadas al Dev; 9 estimadas y 2 sin puntos. |
| Sprint 1 | **Cerrado** (hace 4 a 2 semanas): 19 puntos comprometidos, 16 completados; la historia sin terminar volvió al backlog. |
| Sprint 2 | **Activo** (empezó hace 4 días): una historia en cada columna del tablero; burndown con 8 de 21 puntos hechos. |
| Sprint 3 | **Planificado**, con una historia. |
| Historial | 16 cambios de estado con fechas reales dentro de cada sprint, para que el burndown y el historial tengan forma. |

Todo se construye con los métodos del dominio (`Sprint.Iniciar`, `Cerrar`, `Historia.CambiarEstado`…), así que los datos cumplen las reglas RN-01 a RN-08.

**Cuándo se ejecuta:**

- Solo en `Development`, después de aplicar las migraciones (`Program.cs`).
- Solo si `Demo:Sembrar` es `true`: `appsettings.Development.json` lo activa y `appsettings.json` lo deja en `false`.
- Es idempotente: si ya existe `po@demo.scrummate.local`, no hace nada.
- Las pruebas de integración lo desactivan (`ApiFactory`) y solo lo llaman de forma explícita en `DbSeederTests`.

## Impacto en contrato de API, base de datos o prompts

- **API:** sin cambios en endpoints.
- **Base de datos:** sin cambios de esquema; solo filas de ejemplo en una base nueva.
- **Prompts:** sin cambios.
- **Módulo B:** puede probar todas las pantallas al entrar con los usuarios demo.
- **Módulo C:** `docker compose` ya usa `ASPNETCORE_ENVIRONMENT=Development`, así que los datos aparecen sin tocar nada. Las E2E pueden usar `po@demo.scrummate.local` / `Demo1234`. En producción `Demo:Sembrar` queda en `false`.

## Alternativas

- Script SQL con `INSERT`: se rompe con cada migración y se salta las reglas del dominio.
- `HasData` de EF Core: mete los datos en las migraciones y obliga a fijar los GUID y las fechas; el sprint activo quedaría con fechas viejas.
- Endpoint `/api/v1/demo/sembrar`: superficie de ataque innecesaria.

## Evidencia de pruebas

Ejecutado el 2026-12-10 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 175 | 175 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

Pruebas nuevas en `Persistencia/DbSeederTests.cs`: idempotencia, login con la clave documentada, 3 miembros, 11 historias, velocidad 19/16, resumen por estado, tablero 1-1-1-1 y burndown en 13 puntos.

**Verificación manual:** API en `Development` contra una base vacía → log `Datos de demostración creados`, login del PO correcto y `GET /proyectos` devuelve **ScrumMate (demo)**. Al reiniciar no vuelve a sembrar (3 usuarios, 11 historias, 3 sprints, 16 cambios de historial). `dotnet format --verify-no-changes` sin cambios.

**Defectos encontrados y corregidos antes de integrar:** ninguno en la API. Una prueba asumía ser la primera en sembrar; ahora solo comprueba que la segunda vez no hace nada.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
