# Mapa de navegación

**Responsable:** Eliana

## Rutas por rol

| Ruta | Pantalla | Quién la ve | Contenido principal |
| --- | --- | --- | --- |
| `/` | Redirección | Público | Redirige a `/proyectos` (o `/login` si no hay sesión) |
| `/login` | `LoginPage` | Público | Formulario de correo y contraseña |
| `/registro` | `RegistroPage` | Público | Formulario de alta de usuario |
| `/proyectos` | `ProyectosPage` | Autenticado | Lista de proyectos del usuario y creación de proyecto |
| `/proyectos/:id` | `ProyectoLayout` | Miembro | Layout común con barra lateral; índice redirige a `backlog` |
| `/proyectos/:id/backlog` | `BacklogPage` | Miembro | Lista ordenable de historias por épica, filtros y panel IA |
| `/proyectos/:id/sprints` | `SprintsPage` | Miembro | Sprints planificados, activo y cerrados; creación (SM) |
| `/proyectos/:id/sprints/:sprintId/planificar` | `PlanificarSprintPage` | Scrum Master | Backlog a la izquierda, sprint a la derecha, puntos comprometidos |
| `/proyectos/:id/tablero` | `TableroPage` | Miembro | Tablero Kanban de 4 columnas del sprint activo y cierre (SM) |
| `/proyectos/:id/historias/:historiaId` | `HistoriaDetallePage` | Miembro | Descripción, criterios de aceptación, puntos, asignado e historial |
| `/proyectos/:id/reportes` | `ReportesPage` | Miembro | Burndown, velocidad, resumen por estado y resumen IA |
| `/proyectos/:id/asistente` | `AsistentePage` | Miembro | Chat en streaming (SSE) con el asistente IA del proyecto |
| `/proyectos/:id/configuracion` | `ConfiguracionPage` | Product Owner | Datos del proyecto, gestión de miembros y roles |
| `*` | `NoEncontradoPage` | Público | Página 404 con enlace a `/proyectos` |

> **Nota sobre permisos:** en el frontend los permisos solo ocultan o muestran botones y opciones de navegación (`GuardRol` y `lib/permisos.ts`). La validación real de seguridad y reglas de negocio vive en la API del Módulo A.

## Diagrama de flujo de pantallas

```mermaid
flowchart LR
  Login["/login"] -->|Inicio de sesión exitoso| Proyectos["/proyectos"]
  Login <-->|Enlace de navegación| Registro["/registro"]
  Proyectos -->|Seleccionar proyecto| Layout["ProyectoLayout (/proyectos/:id)"]

  subgraph Proyecto["Dentro del proyecto"]
    Backlog["Backlog (/backlog)"]
    Sprints["Sprints (/sprints)"]
    Planificar["Planificar Sprint (SM)"]
    Tablero["Tablero Kanban (/tablero)"]
    Detalle["Detalle de Historia"]
    Reportes["Reportes (/reportes)"]
    Asistente["Asistente IA (/asistente)"]
    Config["Configuración (PO)"]

    Backlog --> Detalle
    Sprints -->|Planificar| Planificar
    Sprints --> Tablero
    Tablero --> Detalle
  end

  Layout --> Backlog
  Layout --> Sprints
  Layout --> Tablero
  Layout --> Reportes
  Layout --> Asistente
  Layout --> Config
```
