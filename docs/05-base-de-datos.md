# Diseño de base de datos

**Responsable:** Albert

PostgreSQL 16 ([ADR-001](adr/ADR-001-postgresql.md)) con 9 tablas, gestionadas por EF Core 8 con migraciones versionadas. Los nombres de tablas, columnas e índices van en `snake_case`; las claves primarias son `uuid` generados por la aplicación.

## Diagrama ER (Mermaid)

```mermaid
erDiagram
    usuarios ||--o{ miembros_proyecto : "es miembro"
    proyectos ||--o{ miembros_proyecto : "tiene"
    usuarios ||--o{ proyectos : "es propietario"
    proyectos ||--o{ epicas : "agrupa"
    proyectos ||--o{ historias : "backlog"
    proyectos ||--o{ sprints : "planifica"
    epicas |o--o{ historias : "clasifica"
    sprints |o--o{ historias : "contiene"
    usuarios |o--o{ historias : "asignada a"
    historias ||--o{ criterios_aceptacion : "se acepta con"
    historias ||--o{ historial_estados : "registra"
    usuarios ||--o{ historial_estados : "mueve"
    proyectos ||--o{ sugerencias_ia : "recibe"
    usuarios ||--o{ sugerencias_ia : "pide"

    usuarios {
        uuid id PK
        varchar nombre
        varchar email UK
        text password_hash
    }
    proyectos {
        uuid id PK
        varchar nombre
        text descripcion
        uuid propietario_id FK
    }
    miembros_proyecto {
        uuid proyecto_id PK, FK
        uuid usuario_id PK, FK
        smallint rol
        timestamptz unido_en
    }
    epicas {
        uuid id PK
        uuid proyecto_id FK
        varchar titulo
        varchar color
    }
    historias {
        uuid id PK
        uuid proyecto_id FK
        uuid epica_id FK
        uuid sprint_id FK
        uuid asignado_a_id FK
        varchar titulo
        smallint prioridad
        smallint puntos
        smallint estado
        int orden_backlog
    }
    criterios_aceptacion {
        uuid id PK
        uuid historia_id FK
        text dado
        text cuando
        text entonces
        boolean cumplido
    }
    sprints {
        uuid id PK
        uuid proyecto_id FK
        varchar nombre
        date fecha_inicio
        date fecha_fin
        smallint estado
        int puntos_comprometidos_al_cierre
    }
    historial_estados {
        uuid id PK
        uuid historia_id FK
        uuid usuario_id FK
        smallint estado_anterior
        smallint estado_nuevo
        timestamptz fecha
    }
    sugerencias_ia {
        uuid id PK
        uuid proyecto_id FK
        uuid usuario_id FK
        smallint tipo
        uuid objetivo_id
        jsonb salida_json
        boolean aceptada
    }
```

## Diccionario de datos

Todas las tablas, salvo `miembros_proyecto`, tienen además `creado_en` y `actualizado_en` (`timestamptz`, en UTC): las dos se fijan al crear la fila y `AppDbContext.SaveChangesAsync` actualiza `actualizado_en` en cada modificación.

### usuarios

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `nombre` | `varchar(100)` | No | Nombre visible |
| `email` | `varchar(150)` | No | Correo en minúsculas; único |
| `password_hash` | `text` | No | Hash BCrypt (factor 11) |

### proyectos

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `nombre` | `varchar(120)` | No | Nombre del proyecto |
| `descripcion` | `text` | Sí | Descripción libre |
| `propietario_id` | `uuid` | No | Usuario que lo creó → `usuarios.id` (Restrict) |

### miembros_proyecto

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `proyecto_id` | `uuid` | No | Clave primaria compuesta → `proyectos.id` (Cascade) |
| `usuario_id` | `uuid` | No | Clave primaria compuesta → `usuarios.id` (Cascade) |
| `rol` | `smallint` | No | 0 ProductOwner · 1 ScrumMaster · 2 Desarrollador |
| `unido_en` | `timestamptz` | No | Fecha en que entró al proyecto |

### epicas

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `proyecto_id` | `uuid` | No | → `proyectos.id` (Cascade) |
| `titulo` | `varchar(150)` | No | Nombre de la épica |
| `descripcion` | `text` | Sí | Descripción libre |
| `color` | `varchar(7)` | No | Color `#RRGGBB` para el tablero |

### historias

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `proyecto_id` | `uuid` | No | → `proyectos.id` (Cascade) |
| `epica_id` | `uuid` | Sí | → `epicas.id` (SetNull) |
| `sprint_id` | `uuid` | Sí | → `sprints.id` (SetNull); `null` = está en el backlog |
| `asignado_a_id` | `uuid` | Sí | → `usuarios.id` (SetNull); debe ser miembro del proyecto |
| `titulo` | `varchar(200)` | No | Título de la historia |
| `descripcion` | `text` | Sí | "Como… quiero… para…" |
| `prioridad` | `smallint` | No | 0 Baja · 1 Media · 2 Alta · 3 Crítica |
| `puntos` | `smallint` | Sí | Fibonacci 1, 2, 3, 5, 8, 13, 21 (RN-04); `null` = sin estimar |
| `estado` | `smallint` | No | 0 PorHacer · 1 EnProgreso · 2 EnRevision · 3 Hecho |
| `orden_backlog` | `integer` | No | Posición en el backlog (solo el PO la cambia, RN-02) |

### criterios_aceptacion

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `historia_id` | `uuid` | No | → `historias.id` (Cascade) |
| `dado` / `cuando` / `entonces` | `text` | No | Criterio en formato Gherkin |
| `cumplido` | `boolean` | No | Todos deben estar en `true` para pasar a Hecho (RN-07) |

### sprints

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `proyecto_id` | `uuid` | No | → `proyectos.id` (Cascade) |
| `nombre` | `varchar(80)` | No | Nombre del sprint |
| `meta` | `text` | Sí | Meta del sprint |
| `fecha_inicio` / `fecha_fin` | `date` | No | Duración máxima de 4 semanas (RN-08) |
| `estado` | `smallint` | No | 0 Planificado · 1 Activo · 2 Cerrado |
| `puntos_comprometidos_al_cierre` | `integer` | Sí | Puntos que había al cerrar; los usa la velocidad |

### historial_estados

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `historia_id` | `uuid` | No | → `historias.id` (Cascade) |
| `usuario_id` | `uuid` | No | Quién movió la historia → `usuarios.id` (Restrict) |
| `estado_anterior` / `estado_nuevo` | `smallint` | No | Mismos valores que `historias.estado` |
| `fecha` | `timestamptz` | No | Momento del cambio; de aquí sale el burndown |

### sugerencias_ia

| Columna | Tipo | Nulo | Descripción |
| --- | --- | --- | --- |
| `id` | `uuid` | No | Clave primaria |
| `proyecto_id` | `uuid` | No | → `proyectos.id` (Cascade) |
| `usuario_id` | `uuid` | No | Quién la pidió → `usuarios.id` (Restrict) |
| `tipo` | `smallint` | No | 0 Historias · 1 Criterios · 2 Estimacion · 3 ResumenSprint · 4 Chat |
| `objetivo_id` | `uuid` | Sí | Historia o sprint al que se refiere (sin clave foránea) |
| `entrada` | `text` | No | Idea o contexto enviado |
| `salida_json` | `jsonb` | No | Respuesta validada del modelo |
| `modelo` | `varchar(50)` | No | Modelo que respondió, por ejemplo `qwen2.5:3b` |
| `duracion_ms` | `integer` | No | Tiempo de respuesta |
| `aceptada` | `boolean` | Sí | `null` pendiente · `true` aceptada · `false` rechazada (RN-10) |

## Índices y restricciones

| Nombre | Tabla | Definición | Para qué |
| --- | --- | --- | --- |
| `ix_usuarios_email` | usuarios | único (`email`) | Un correo por cuenta; el login busca por aquí |
| `ux_sprints_un_activo_por_proyecto` | sprints | único (`proyecto_id`) donde `estado = 1` | **RN-01**: un solo sprint activo por proyecto, también con peticiones simultáneas |
| `ck_sprints_fechas` | sprints | `fecha_fin > fecha_inicio` | Fechas coherentes |
| `ck_sprints_puntos_al_cierre` | sprints | `puntos_comprometidos_al_cierre IS NULL OR >= 0` | Sin puntos negativos |
| `ck_historias_puntos_fibonacci` | historias | `puntos IS NULL OR puntos IN (1, 2, 3, 5, 8, 13, 21)` | **RN-04** también en la base |
| `ix_historias_proyecto_id_orden_backlog` | historias | (`proyecto_id`, `orden_backlog`) | Listar el backlog en orden |
| `ix_historias_sprint_id` | historias | (`sprint_id`) | Tablero y burndown del sprint |
| `ix_historias_epica_id`, `ix_historias_asignado_a_id` | historias | una columna cada uno | Claves foráneas |
| `ix_historial_estados_historia_id_fecha` | historial_estados | (`historia_id`, `fecha`) | Burndown y "días en el estado" del resumen |
| `ix_sugerencias_ia_proyecto_id_tipo` | sugerencias_ia | (`proyecto_id`, `tipo`) | Sugerencias de un proyecto por tipo |
| `ix_criterios_aceptacion_historia_id`, `ix_epicas_proyecto_id`, `ix_miembros_proyecto_usuario_id`, `ix_proyectos_propietario_id`, `ix_historial_estados_usuario_id`, `ix_sugerencias_ia_usuario_id` | varias | una columna cada uno | Claves foráneas |

**Borrados:** borrar un proyecto borra en cascada sus miembros, épicas, historias, sprints y sugerencias; borrar una historia borra sus criterios y su historial. Borrar una épica o un sprint deja `historias.epica_id` o `sprint_id` en `null`. No se puede borrar un usuario que creó proyectos, movió historias o pidió sugerencias (Restrict).

Las reglas que necesitan datos de varias filas (RN-05, RN-06, RN-07, RN-09) se comprueban en el dominio, no con restricciones de la base.

## Política de migraciones

| Migración | Commit | Qué cambia |
| --- | --- | --- |
| `20261128035146_Inicial` | 2 | Todas las tablas, índices y checks del esquema |
| `20261203180345_SprintPuntosAlCierre` | 9 | `sprints.puntos_comprometidos_al_cierre` y su check |
| `20261205025839_SugerenciaObjetivo` | 11 | `sugerencias_ia.objetivo_id` e índice (`proyecto_id`, `tipo`) |

- Se generan con `dotnet ef migrations add <Nombre> -p src/ScrumMate.Infrastructure -s src/ScrumMate.Api -o Persistence/Migrations` y se suben en el mismo PR que el cambio del modelo.
- Una migración ya fusionada en `develop` **nunca se edita**: cualquier cambio es una migración nueva.
- En `Development` (Docker Compose) la API aplica las pendientes al arrancar.
- **Fuera de `Development` la API no las aplica: lo hace un Job.** En Kubernetes (staging y demo), el Job `migraciones` (`k8s/base/jobs.yaml`) corre antes de actualizar la API con la imagen `scrummate-migraciones`, que contiene el bundle de EF Core (`dotnet ef migrations bundle`, etapa `migraciones` del `backend/Dockerfile`). El pipeline espera a que termine (`kubectl wait --for=condition=complete job/migraciones`); el detalle está en `docs/09-plan-implementacion.md` ([RFC-C-02](rfc/RFC-C-02-despliegue-kind-y-release.md)).
- Las pruebas de integración aplican todas las migraciones sobre una base vacía en cada ejecución ([RFC-A-10](rfc/RFC-A-10-pruebas-integracion.md)), así que una migración rota hace fallar CI.
- Para volver atrás en local: `dotnet ef database update <MigraciónAnterior>`; en un entorno compartido se prefiere una migración nueva que revierta el cambio.
- El detalle de cada una está en `backend/src/ScrumMate.Infrastructure/Persistence/Migrations/README.md`.
