# ADR-001: Usar PostgreSQL como base de datos

- **Estado:** Aceptado
- **Fecha:** 2026-11-21 (decisión, en la propuesta del proyecto) · documentado el 2026-12-11
- **Autor:** Albert

## Contexto

ScrumMate guarda datos muy relacionados: proyectos, miembros con rol, épicas, historias, criterios, sprints, historial de estados y sugerencias de IA. Varias reglas de negocio dependen de que la base no acepte datos incoherentes, por ejemplo un solo sprint activo por proyecto (RN-01) aunque lleguen dos peticiones a la vez. Además, la respuesta del modelo de IA es un JSON cuya forma cambia según el tipo de sugerencia.

La base tenía que correr igual en el PC de cada integrante, en Docker Compose, en las pruebas de CI y en Kubernetes, sin licencias y con soporte de primera en EF Core.

## Decisión

Usar **PostgreSQL 16** con **EF Core 8** y el proveedor **Npgsql** (`Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.11), con migraciones versionadas en el repositorio.

Se aprovechan estas capacidades de PostgreSQL:

| Capacidad | Uso en ScrumMate |
| --- | --- |
| Índice único **parcial** | `ux_sprints_un_activo_por_proyecto` (`estado = 1`) garantiza RN-01 en la base |
| Restricciones `CHECK` | Puntos Fibonacci (RN-04), `fecha_fin > fecha_inicio`, puntos al cierre ≥ 0 |
| `jsonb` | `sugerencias_ia.salida_json` guarda la respuesta validada del modelo |
| `date` y `timestamptz` | Fechas de sprint sin hora; historial en UTC para el burndown |
| Imagen oficial `postgres:16` | La misma en Compose, CI (servicio del job), Testcontainers y k8s |

## Alternativas consideradas

- **SQL Server:** el equipo ya lo conoce por .NET, pero la imagen pesa más, pide aceptar licencia (EULA) y no tiene índices parciales tan simples. En Linux y en CI es más incómodo.
- **MySQL / MariaDB:** sin índices únicos parciales ni un tipo JSON con índices tan maduro; RN-01 habría quedado solo en el código.
- **SQLite:** muy simple, pero no sirve para varios usuarios a la vez ni para el despliegue en Kubernetes, y su dialecto difiere del de producción.
- **MongoDB:** los datos son claramente relacionales (claves foráneas, cascadas); habría que reimplementar la integridad en la aplicación.

## Consecuencias

- La integridad más importante está también en la base: un error en el código no puede dejar dos sprints activos ni puntos inválidos.
- Las pruebas de integración corren contra PostgreSQL real (Testcontainers) en lugar de una base en memoria, y aplican todas las migraciones en cada ejecución ([RFC-A-10](../rfc/RFC-A-10-pruebas-integracion.md)).
- Hace falta un contenedor más en local y un StatefulSet con volumen en Kubernetes.
- El esquema solo cambia por migraciones de EF Core; una migración fusionada no se edita ([docs/05](../05-base-de-datos.md#política-de-migraciones)).

## Dónde se aplicó

| Commit | Fecha | Qué hizo |
| --- | --- | --- |
| `5107a37` | 2026-11-26 | Esqueleto: Npgsql, `AppDbContext` y `postgres:16` en Compose |
| `b84684d` | 2026-11-30 | Esquema completo y migración `Inicial` con índices y checks |
| `fb7235e` | 2026-12-02 | `UnitOfWork` traduce el índice parcial a 409 RN-01 |
| `85194ca` | 2026-12-03 | Migración `SprintPuntosAlCierre` |
| `7652b0a` | 2026-12-04 | Migración `SugerenciaObjetivo` |
| `4607d74` | 2026-12-09 | Pruebas de integración con Testcontainers `postgres:16` y health check de PostgreSQL |
