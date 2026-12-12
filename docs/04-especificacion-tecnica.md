# Especificación técnica

**Responsable:** Albert

## Arquitectura y capas

El backend es una API REST en ASP.NET Core 8 con Clean Architecture: cuatro proyectos y las dependencias apuntan hacia el dominio ([ADR-004](adr/ADR-004-clean-architecture.md)).

```mermaid
flowchart LR
    Web["web (React + Nginx)"] -->|"/api/v1 · JWT"| Api
    subgraph Backend
        Api["ScrumMate.Api<br/>controladores, middleware, Program.cs"]
        App["ScrumMate.Application<br/>casos de uso MediatR, validadores, interfaces"]
        Dom["ScrumMate.Domain<br/>entidades, reglas RN-01 a RN-10"]
        Inf["ScrumMate.Infrastructure<br/>EF Core, JWT, BCrypt, Ollama"]
        Api --> App
        Api --> Inf
        Inf --> App
        App --> Dom
    end
    Inf --> Db[("PostgreSQL 16")]
    Inf --> Ollama["Ollama · qwen2.5:3b"]
```

| Proyecto | Depende de | Contiene |
| --- | --- | --- |
| `ScrumMate.Domain` | nada | Entidades (`Proyecto`, `Historia`, `Sprint`…), enums y las reglas de negocio dentro de sus métodos. Lanza `ReglaNegocioException` con el código de la regla. |
| `ScrumMate.Application` | Domain | Un comando o consulta de MediatR por caso de uso, con su handler y su validador de FluentValidation; DTOs; interfaces de repositorios, `IUnitOfWork`, `ILlmProvider`, `IAsistenteIaService`. |
| `ScrumMate.Infrastructure` | Application | `AppDbContext` (EF Core + Npgsql, nombres en snake_case), repositorios, `UnitOfWork`, JWT, BCrypt, `AutorizacionProyecto`, `OllamaProvider`, `FilePromptRepository`, health checks y `DbSeeder`. |
| `ScrumMate.Api` | Application, Infrastructure | 6 controladores, `ManejoErroresMiddleware`, autenticación, CORS, Swagger, health checks y arranque. |

**Recorrido de una petición:**

1. `UseSerilogRequestLogging` registra la petición y el código final.
2. `ManejoErroresMiddleware` captura cualquier excepción y la convierte en ProblemDetails (tabla de abajo).
3. CORS (`Cors:Origen`), autenticación JWT y autorización (`[Authorize]`).
4. El controlador envía un comando o consulta con `IMediator.Send` (o `CreateStream` para el chat).
5. `ValidationBehavior` (y `StreamValidationBehavior` en el chat) ejecuta los validadores; si alguno falla, el handler no se ejecuta.
6. El handler comprueba el rol con `IAutorizacionProyecto`, carga las entidades por los repositorios, llama a los métodos del dominio y guarda con `IUnitOfWork.GuardarCambiosAsync`.
7. Devuelve un DTO; las entidades nunca salen de la API.

**De excepción a respuesta HTTP:**

| Excepción | HTTP | Cuándo |
| --- | --- | --- |
| `ValidationException` | 400 | Un validador falló; `errors` trae los mensajes por campo |
| `ArgumentException` | 400 | Un valor inválido que detecta el dominio |
| `CredencialesInvalidasException` | 401 | Correo o contraseña incorrectos |
| `ProhibidoException` | 403 | No es miembro o no tiene el rol |
| `NoEncontradoException` | 404 | El recurso no existe |
| `ConflictoException` | 409 | Correo repetido, ya es miembro, asignado no miembro… |
| `ReglaNegocioException` | 409 | Una regla RN-XX; `detail` = "Regla RN-XX" |
| `RespuestaIaInvalidaException` | 502 | El modelo no devolvió el JSON esperado tras el reintento |
| `IaNoDisponibleException` | 503 | Ollama apagado, sin modelo o sin respuesta a tiempo |
| cualquier otra | 500 | Error inesperado (se registra en el log) |

El índice único `ux_sprints_un_activo_por_proyecto` también se traduce a 409 RN-01 en `UnitOfWork`, por si dos peticiones inician sprints a la vez.

## Endpoints y contrato

### Autenticación (implementado)

| Método | Ruta | Acceso | Cuerpo | Respuestas |
| --- | --- | --- | --- | --- |
| POST | `/api/v1/auth/registro` | Público | `{ nombre, email, password }` | 201 `UsuarioDto` · 400 errores por campo · 409 correo repetido |
| POST | `/api/v1/auth/login` | Público | `{ email, password }` | 200 `{ token, expiraEn, usuario }` · 401 credenciales incorrectas |
| GET | `/api/v1/auth/yo` | Token | — | 200 `UsuarioDto` · 401 sin token o vencido |

- `UsuarioDto` = `{ id, nombre, email }`.
- Contraseña: de 8 a 72 caracteres, con al menos una letra y un número. Se guarda con BCrypt (factor 11).
- El correo se guarda y se busca en minúsculas.
- El token es un JWT HS256 con los claims `sub` (id), `email` y `name`; dura `Jwt:ExpiracionMinutos` (480 por defecto).
- Se envía en cada petición como `Authorization: Bearer <token>`.
- Los errores siguen el formato ProblemDetails; en un 400 el objeto `errors` trae los mensajes por campo (`nombre`, `email`, `password`).
- Un endpoint que todavía no está implementado responde 501.

### Proyectos (implementado)

| Método | Ruta | Rol | Cuerpo | Respuestas |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/proyectos` | Autenticado | — | 200 lista de `ProyectoResumenDto` |
| POST | `/api/v1/proyectos` | Autenticado | `{ nombre, descripcion? }` | 201 `{ id }` · 400 |
| GET | `/api/v1/proyectos/{id}` | Miembro | — | 200 `ProyectoDetalleDto` · 403 · 404 |
| PUT | `/api/v1/proyectos/{id}` | Product Owner | `{ nombre, descripcion? }` | 204 · 400 · 403 · 404 |
| DELETE | `/api/v1/proyectos/{id}` | Product Owner | — | 204 · 403 · 404 |
| POST | `/api/v1/proyectos/{id}/miembros` | Product Owner | `{ email, rol }` | 201 `MiembroDto` · 400 · 403 · 404 correo sin cuenta · 409 ya es miembro |
| PUT | `/api/v1/proyectos/{id}/miembros/{usuarioId}` | Product Owner | `{ rol }` | 204 · 403 · 409 RN-09 |
| DELETE | `/api/v1/proyectos/{id}/miembros/{usuarioId}` | Product Owner, o el propio miembro para salir | — | 204 · 403 · 409 RN-09 |

- `ProyectoResumenDto` = `{ id, nombre, descripcion, miRol, cantidadMiembros }`.
- `ProyectoDetalleDto` = `{ id, nombre, descripcion, miembros: [{ usuarioId, nombre, email, rol }] }`, con los miembros ordenados por rol.
- Quien crea el proyecto queda como Product Owner.
- Nombre de 1 a 120 caracteres; descripción opcional de hasta 1000.
- Permisos: un proyecto que no existe responde 404; si el usuario no es miembro o no tiene el rol requerido, 403.
- Para agregar a alguien, esa persona debe tener cuenta en ScrumMate; se busca por correo, sin importar mayúsculas.
- RN-09: no se puede quitar ni cambiar de rol al único Product Owner (409). Primero hay que nombrar a otro.
- Eliminar un proyecto borra en cascada sus miembros, épicas, sprints, historias y sugerencias de IA.
- Los enums viajan como texto en toda la API: `"ProductOwner"`, `"ScrumMaster"`, `"Desarrollador"`.

### Backlog (implementado)

| Método | Ruta | Rol | Cuerpo | Respuestas |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/proyectos/{id}/epicas` | Miembro | — | 200 lista de `EpicaDto` |
| POST | `/api/v1/proyectos/{id}/epicas` | Product Owner | `{ titulo, descripcion?, color? }` | 201 `EpicaDto` · 400 · 403 |
| GET | `/api/v1/proyectos/{id}/historias` | Miembro | — | 200 lista de `HistoriaDto` en orden de backlog |
| POST | `/api/v1/proyectos/{id}/historias` | Product Owner | `{ titulo, descripcion?, prioridad, epicaId? }` | 201 `HistoriaDto` · 400 · 403 · 404 épica |
| PUT | `/api/v1/proyectos/{id}/backlog/orden` | Product Owner | `{ historiaIds: [...] }` (todas, en el orden deseado) | 204 · 403 · 409 |
| GET | `/api/v1/historias/{id}` | Miembro | — | 200 `HistoriaDetalleDto` · 404 |
| PUT | `/api/v1/historias/{id}` | Product Owner | `{ titulo, descripcion?, prioridad, epicaId? }` | 200 `HistoriaDto` · 403 · 404 |
| DELETE | `/api/v1/historias/{id}` | Product Owner | — | 204 · 403 · 409 si está en un sprint |
| PATCH | `/api/v1/historias/{id}/estimacion` | Miembro | `{ puntos }` | 200 `HistoriaDto` · 409 RN-04 |
| POST | `/api/v1/historias/{id}/criterios` | Product Owner | `{ dado, cuando, entonces }` | 201 `CriterioDto` · 400 · 403 |

- `EpicaDto` = `{ id, titulo, descripcion, color }`. El color es `#RRGGBB` (por defecto `#4F46E5`).
- `HistoriaDto` = `{ id, titulo, descripcion, prioridad, puntos, estado, ordenBacklog, epicaId, sprintId, asignadoAId }`.
- `HistoriaDetalleDto` = `{ historia, criterios: [{ id, dado, cuando, entonces, cumplido }] }`.
- Prioridad: `"Baja"`, `"Media"`, `"Alta"` o `"Critica"`. Estado: `"PorHacer"`, `"EnProgreso"`, `"EnRevision"` o `"Hecho"`.
- Una historia nueva queda al final del backlog, en estado `PorHacer` y sin puntos.
- El backlog trae todas las historias del proyecto; las que están en un sprint traen su `sprintId`, para que el frontend las agrupe.

### Sprints (implementado)

| Método | Ruta | Rol | Cuerpo | Respuestas |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/proyectos/{id}/sprints` | Miembro | — | 200 lista de `SprintDto` (del más antiguo al más reciente) |
| POST | `/api/v1/proyectos/{id}/sprints` | Scrum Master | `{ nombre, meta?, fechaInicio, fechaFin }` | 201 `{ id }` · 400 · 403 · 409 RN-08 |
| GET | `/api/v1/sprints/{id}` | Miembro | — | 200 `SprintDto` · 404 |
| POST | `/api/v1/sprints/{id}/iniciar` | Scrum Master | — | 204 · 403 · 409 RN-01 o si no está planificado |
| POST | `/api/v1/sprints/{id}/cerrar` | Scrum Master | — | 204 · 403 · 409 RN-06 o si no está activo |
| POST | `/api/v1/sprints/{id}/historias/{historiaId}` | Scrum Master | — | 204 · 403 · 404 · 409 RN-05 |
| DELETE | `/api/v1/sprints/{id}/historias/{historiaId}` | Scrum Master | — | 204 · 403 · 409 |

- `SprintDto` = `{ id, nombre, meta, fechaInicio, fechaFin, estado, puntosComprometidos, puntosCompletados }`.
- Las fechas viajan como `"AAAA-MM-DD"`. Estado: `"Planificado"`, `"Activo"` o `"Cerrado"`.
- Ciclo de vida: `Planificado` → `Activo` → `Cerrado`. Un sprint cerrado ya no se modifica.
- RN-08: la fecha de fin es posterior a la de inicio y el sprint dura de 7 a 28 días, contando ambos días.
- RN-01: si dos personas inician un sprint a la vez, el índice único de la base de datos frena al segundo y la API responde 409 RN-01, no 500.
- RN-05: para meter una historia en el sprint debe tener puntos. Una historia no puede estar en dos sprints.
- Se puede quitar una historia de un sprint planificado o activo, salvo que ya esté en `Hecho`. Al quitarla vuelve al backlog como `PorHacer`.
- Al cerrar, las historias `PorHacer` y `EnProgreso` vuelven al backlog como `PorHacer`; las `Hecho` se quedan en el sprint. Los puntos que había justo antes de cerrar se guardan en `sprints.puntos_comprometidos_al_cierre`, así que `puntosComprometidos` de un sprint cerrado sigue mostrando todo lo comprometido.
- Para ver las historias de un sprint, el frontend usa el backlog y filtra por `sprintId`, o el tablero Kanban.

### Tablero Kanban (implementado)

| Método | Ruta | Rol | Cuerpo | Respuestas |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/sprints/{id}/tablero` | Miembro | — | 200 `TableroDto` · 403 · 404 |
| PATCH | `/api/v1/historias/{id}/estado` | Miembro | `{ nuevoEstado }` | 200 `HistoriaDto` · 400 · 403 · 409 RN-07 |
| PATCH | `/api/v1/historias/{id}/asignacion` | Miembro | `{ usuarioId }` (o `null` para quitar) | 200 `HistoriaDto` · 403 · 409 si no es miembro |
| PATCH | `/api/v1/criterios/{id}` | Miembro | `{ cumplido }` | 200 `CriterioDto` · 403 · 404 · 409 RN-07 |

- `TableroDto` = `{ sprintId, columnas: [{ estado, puntos, historias: [HistoriaDto] }] }`. Siempre trae 4 columnas en este orden: `PorHacer`, `EnProgreso`, `EnRevision`, `Hecho`. Dentro de cada columna, las historias van en el orden del backlog.
- Solo se mueven historias que están en un sprint **activo** (409 `HISTORIA-SIN-SPRINT` o `SPRINT-NO-ACTIVO`).
- Entre `PorHacer`, `EnProgreso` y `EnRevision` se mueve libremente. A `Hecho` solo se llega desde `EnRevision` y con todos los criterios cumplidos (RN-07). Desde `Hecho` se puede reabrir.
- Cada cambio de estado guarda una fila en `historial_estados` (estado anterior, nuevo, usuario y fecha UTC). Es la base del burndown (commit 9). Mover a la misma columna no guarda nada.
- En una historia en `Hecho` no se desmarcan criterios: primero hay que reabrirla.

### Reportes (implementado)

| Método | Ruta | Rol | Respuestas |
| --- | --- | --- | --- |
| GET | `/api/v1/sprints/{id}/burndown` | Miembro | 200 `BurndownDto` · 403 · 404 |
| GET | `/api/v1/proyectos/{id}/velocidad` | Miembro | 200 lista de `VelocidadDto` · 403 |
| GET | `/api/v1/proyectos/{id}/resumen-estados` | Miembro | 200 `ResumenEstadosDto` · 403 |

- `BurndownDto` = `{ sprintId, estado, puntosTotales, puntos: [{ fecha, puntosRestantes, puntosIdeales }] }`. Trae un punto por día, desde `fechaInicio` hasta `fechaFin`.
  - `puntosTotales`: puntos comprometidos del sprint (los guardados al cierre, si está cerrado).
  - `puntosIdeales`: línea recta desde el total hasta 0, con 2 decimales.
  - `puntosRestantes`: total − puntos de las historias que al final de ese día estaban en `Hecho`. Sale de `historial_estados`, así que una historia reabierta vuelve a sumar.
  - Es `null` en los días que aún no han llegado y en todo un sprint planificado: el frontend no dibuja esos puntos.
  - El último día refleja el estado final, aunque el sprint se haya cerrado después de su fecha de fin.
  - Los días se cuentan en UTC, igual que el historial.
  - Limitación: una historia que entra al sprint ya empezado cuenta en el total desde el primer día.
- `VelocidadDto` = `{ sprintId, sprint, comprometidos, completados }`. Solo incluye sprints cerrados, del más antiguo al más reciente. La velocidad media la calcula el frontend.
- `ResumenEstadosDto` = `{ porHacer, enProgreso, enRevision, hecho, total }`. Cuenta todas las historias del proyecto, en el backlog y en los sprints.

### Asistente de IA: conexión (implementado)

La IA corre en local con **Ollama** (modelo `qwen2.5:3b` por defecto). Ninguna parte de ScrumMate depende de ella: si Ollama está apagado, todo lo demás sigue funcionando y solo fallan las funciones de IA.

| Método | Ruta | Rol | Respuesta |
| --- | --- | --- | --- |
| GET | `/api/v1/ia/estado` | Autenticado | 200 `{ disponible, modelo, mensaje }` |
| GET | `/health` | Público | 200 si la API está viva (no revisa dependencias) |
| GET | `/health/ready` | Público | 200 con `{ estado, dependencias }` (`postgres` y `ollama`). Si Ollama no responde: `Degraded`, sigue siendo 200. Si PostgreSQL no responde: `Unhealthy`, **503** |

- `ia/estado` sirve para que el frontend active o desactive los botones de IA y muestre el `mensaje` (por ejemplo, "el modelo no está descargado").
- Errores de las funciones de IA (commit 11):
  - **503** "El asistente de IA no está disponible.": Ollama apagado, modelo sin descargar o más de `Ollama:TimeoutSegundos` (120 s) sin respuesta.
  - **502** "El asistente de IA respondió algo que no se pudo usar.": el modelo no devolvió el JSON esperado.
- Configuración (`appsettings.json` o variables de entorno): `Ollama__BaseUrl`, `Ollama__Model`, `Ollama__TimeoutSegundos`, `Ollama__RutaPrompts`.

**Piezas:**
- `OllamaProvider` llama a `POST /api/chat`: con `format: "json"` cuando se espera JSON, y con `stream: true` para el chat (lee NDJSON línea a línea).
- `FilePromptRepository` lee `prompts/<nombre>.vN.md`, quita la cabecera `---` y reemplaza `{{variable}}`. Si falta una variable, falla en lugar de enviar el prompt incompleto. Una prueba unitaria comprueba que las 5 plantillas reales usan exactamente las variables que declaran.
- `LlmRespuestaValidator` acepta JSON envuelto en ```` ```json ```` o con texto alrededor y no distingue mayúsculas en los campos. Exige que los textos obligatorios no vengan vacíos y que las listas existan; el error indica el campo, por ejemplo `criterios[1].cuando`.

### Asistente de IA: funciones (implementado)

| Método | Ruta | Rol | Cuerpo | Respuesta |
| --- | --- | --- | --- | --- |
| POST | `/api/v1/proyectos/{id}/ia/historias` | Product Owner | `{ idea }` (10 a 2000 caracteres) | 200 `{ sugerenciaId, historias: [{ titulo, comoUn, quiero, para, prioridad }] }` |
| POST | `/api/v1/historias/{id}/ia/criterios` | Product Owner | — | 200 `{ sugerenciaId, criterios: [{ dado, cuando, entonces }] }` |
| POST | `/api/v1/historias/{id}/ia/estimacion` | Miembro | — | 200 `{ sugerenciaId, puntos, justificacion }` |
| POST | `/api/v1/sprints/{id}/ia/resumen` | Miembro | — | 200 `{ sugerenciaId, avance, bloqueos, riesgos, recomendacion }` |
| POST | `/api/v1/proyectos/{id}/ia/chat` | Miembro | `{ pregunta }` | 200 `text/event-stream` |
| POST | `/api/v1/ia/sugerencias/{id}/aceptar` | PO (historias, criterios) · miembro (estimación) | `{ salidaEditadaJson? }` o vacío | 200 `{ sugerenciaId, tipo, idsCreados, puntosAplicados }` · 400 · 409 |
| POST | `/api/v1/ia/sugerencias/{id}/rechazar` | Miembro | — | 204 · 409 |

**RN-10: sugerir no es guardar.**
- Cada respuesta del modelo se guarda en `sugerencias_ia` como **pendiente** (`aceptada = null`), con el modelo, el tiempo que tardó y, si aplica, la historia o el sprint (`objetivo_id`).
- El backlog no cambia hasta llamar a `aceptar`:
  - **Historias**: se crean al final del backlog. La descripción es "Como {comoUn}, quiero {quiero} para {para}.".
  - **Criterios**: se agregan a la historia.
  - **Estimación**: estima la historia, con RN-04.
- `salidaEditadaJson` es la versión que el usuario revisó, por ejemplo `JSON.stringify({ historias })` con solo las que eligió. Pasa por las mismas reglas que la respuesta del modelo; si no las cumple, responde 400 y no se crea nada.
- Una sugerencia aceptada o rechazada no se vuelve a aceptar (409 RN-10). El resumen y el chat son informativos (409 `SUGERENCIA-NO-ACEPTABLE`).

**Calidad de las respuestas:**
- El servicio pide JSON al modelo y lo valida.
- Si no sirve (campo vacío, lista vacía, puntos fuera de 1-2-3-5-8-13-21), **reintenta una vez** explicándole el error. Si tampoco sirve, responde 502 y no guarda nada.
- Recorta los textos largos al máximo de cada campo y se queda con un máximo de 6 historias y 5 criterios.

**Contexto que recibe el modelo:**
- Historias: nombre y descripción del proyecto, más la idea.
- Criterios y estimación: título, descripción y criterios de la historia.
- Resumen: meta, fechas y, por cada historia, estado, puntos y días en su estado actual (según `historial_estados`).
- Chat: sprint activo y sus puntos, historias por estado y las primeras 40 historias del proyecto. Solo datos del proyecto: el modelo es local y nada sale de la máquina.

**Chat en streaming (SSE):**
- Cada fragmento llega como `data: "<texto en JSON>"` y el final como `data: [DONE]`.
- Los errores antes del primer fragmento (400, 403, 503) llegan como ProblemDetails normales. Si Ollama se cae a mitad de respuesta, llega un último fragmento "[El asistente se interrumpió: …]" y luego `[DONE]`.
- La respuesta lleva `X-Accel-Buffering: no` para que Nginx no la acumule.

### Errores de formato (400)

Si el cuerpo no se puede leer (JSON mal formado, un enum que no existe como `"Volando"`, una fecha imposible o un cuerpo vacío), la API responde 400 con el mismo formato y en español:

```json
{ "title": "Hay datos inválidos en la solicitud.", "status": 400, "errors": { "nuevoEstado": ["El valor enviado no es válido."] } }
```

Los 43 endpoints de los 6 controladores están en las tablas de arriba. Swagger los lista con sus esquemas en `http://localhost:5080/swagger` (Compose) cuando la API corre.

## Flujo de la IA

Toda función de IA sigue el mismo camino: el modelo **sugiere**, la API valida y guarda la sugerencia como pendiente, y solo al aceptar cambia el backlog (RN-10, [ADR-002](adr/ADR-002-ollama-local.md)).

```mermaid
sequenceDiagram
    actor U as Usuario
    participant W as web
    participant A as API (AsistenteIaService)
    participant P as prompts/*.v1.md
    participant O as Ollama
    participant D as PostgreSQL
    U->>W: Pide sugerencias (idea, historia o sprint)
    W->>A: POST .../ia/...
    A->>P: Plantilla + variables del proyecto
    A->>O: POST /api/chat (format: json)
    O-->>A: JSON
    alt JSON no válido
        A->>O: Reintento con el error explicado
        O-->>A: JSON
    end
    A->>D: sugerencias_ia (aceptada = null)
    A-->>W: { sugerenciaId, ... } · "Sugerido por IA"
    U->>W: Revisa, edita y acepta
    W->>A: POST /ia/sugerencias/{id}/aceptar
    A->>D: Crea historias / criterios / puntos
```

| Paso | Pieza | Detalle |
| --- | --- | --- |
| 1. Plantilla | `FilePromptRepository` | Lee `prompts/<nombre>.v1.md`, quita la cabecera y reemplaza `{{variables}}`. Falla si falta una. |
| 2. Llamada | `OllamaProvider` (`ILlmProvider`) | `POST /api/chat` con `format: "json"`; el chat usa `stream: true`. Tiempo máximo `Ollama:TimeoutSegundos`. |
| 3. Validación | `LlmRespuestaValidator` | Extrae el JSON aunque venga con texto alrededor y comprueba campos obligatorios, listas y puntos Fibonacci. |
| 4. Reintento | `AsistenteIaService` | Un solo reintento con el error en el mensaje; si vuelve a fallar → 502 y no se guarda nada. |
| 5. Registro | `sugerencias_ia` | Tipo, entrada, salida JSON, modelo, duración y objetivo; `aceptada = null`. |
| 6. Aceptar o rechazar | `AceptarSugerenciaHandler`, `RechazarSugerenciaHandler` | Aceptar aplica los cambios (con `salidaEditadaJson` si el usuario editó). Una sugerencia ya resuelta → 409 RN-10. |

Las plantillas cambian por PR como el código; una prueba unitaria comprueba que las 5 usan exactamente las variables que declaran. En CI y en las pruebas de integración, `FakeLlmProvider` reemplaza a Ollama con respuestas fijas.

## Seguridad

| Tema | Cómo se hace |
| --- | --- |
| Autenticación | JWT HS256 firmado con `Jwt:Secret` (mínimo 32 caracteres). Se validan emisor, audiencia, firma y vencimiento, con 1 minuto de tolerancia. Dura `Jwt:ExpiracionMinutos` (480). |
| Contraseñas | BCrypt con factor 11. Nunca se guardan ni se registran en texto plano. Política: 8 a 72 caracteres, al menos una letra y un número. |
| Autorización | Todo endpoint, salvo registro, login y health, exige token. Cada handler llama a `IAutorizacionProyecto.ExigirMiembroAsync` o `ExigirRolAsync` (PO, SM o Dev por proyecto). Un usuario ajeno recibe 403. |
| Reglas por rol | Solo el PO crea y prioriza historias (RN-02); solo el SM crea, inicia y cierra sprints (RN-03); siempre queda al menos un PO (RN-09). |
| Entradas | FluentValidation en cada comando; JSON mal formado o enums inválidos → 400 en español, sin detalles internos. |
| Errores | `ManejoErroresMiddleware` devuelve ProblemDetails sin pila de llamadas; los 500 se registran con Serilog. |
| CORS | Solo el origen `Cors:Origen` (por defecto `http://localhost:5173`). |
| Secretos | Fuera del repositorio: `.env` (ignorado por Git), GitHub Secrets y `k8s/base/secret.example.yaml` como plantilla. `appsettings.json` deja `Jwt:Secret` vacío. |
| IA y datos | El modelo corre en local (Ollama): los datos del proyecto no salen de la máquina. Lo que genera no se guarda sin que el usuario lo acepte (RN-10). |
| Datos demo | Solo en `Development` con `Demo:Sembrar=true`; en producción queda en `false`. |

## Configuración

La API lee `appsettings.json`, luego `appsettings.{Entorno}.json` y luego variables de entorno; cada nivel pisa al anterior. En variables, `:` se escribe `__` (por ejemplo `Jwt__Secret`).

| Clave | Valor por defecto | Para qué sirve |
| --- | --- | --- |
| `ConnectionStrings:Default` | `Host=localhost;Port=5432;Database=scrummate;…` | Conexión a PostgreSQL. En Compose: `Host=db`. |
| `Jwt:Secret` | vacío (Development trae uno de prueba) | Clave para firmar los tokens. **Obligatoria** fuera de Development. |
| `Jwt:Issuer` / `Jwt:Audience` | `scrummate` / `scrummate-web` | Emisor y audiencia del token. |
| `Jwt:ExpiracionMinutos` | `480` | Duración de la sesión. |
| `Ollama:BaseUrl` | `http://localhost:11434` | Dirección de Ollama. En Compose: `http://ollama:11434`. |
| `Ollama:Model` | `qwen2.5:3b` | Modelo que usa el asistente. |
| `Ollama:TimeoutSegundos` | `120` | Tiempo máximo de una respuesta antes del 503. |
| `Ollama:RutaPrompts` | `../../../prompts` | Carpeta de las plantillas. En la imagen Docker: `/app/prompts`. |
| `Demo:Sembrar` | `false` (`true` en Development) | Crea los datos de demostración al arrancar ([RFC-A-11](rfc/RFC-A-11-datos-demo.md)). |
| `Cors:Origen` | `http://localhost:5173` | Origen del frontend permitido. |
| `Serilog:MinimumLevel` | `Information` | Nivel del log; EF Core y ASP.NET Core en `Warning`. |
| `ASPNETCORE_ENVIRONMENT` | `Production` | `Development` aplica migraciones al arrancar, siembra la demo y carga `appsettings.Development.json`. |

Las variables que usa Docker Compose están en `.env.example`; en Kubernetes, en `k8s/base/configmap.yaml` y en el Secret.
