# RFC-A-03: Proyectos, miembros y roles

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-11-30 · **RFC redactado:** 2026-12-09
- **Commits:** `5d00eed` feat(proyectos): crear, listar, ver, editar y eliminar proyectos, `fbcb2ce` feat(proyectos): gestión de miembros y roles
- **Integración en `develop`:** merge `550e89c (PR #4)` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

Cada proyecto necesita su equipo con roles Scrum (Product Owner, Scrum Master, Desarrollador), porque los permisos de backlog y sprints dependen del rol dentro de ese proyecto.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Proyectos | Crear (el creador queda como Product Owner), listar los míos, ver, editar y eliminar. |
| Miembros | Agregar por correo, cambiar rol y quitar; un miembro puede salir por sí mismo. |
| Autorización | `AutorizacionProyecto`: 404 si el proyecto no existe, 403 si no eres miembro o no tienes el rol. |
| JSON | Los enums viajan como texto (`"ProductOwner"`). |

**Endpoints:**

- `GET/POST /api/v1/proyectos`
- `GET/PUT/DELETE /api/v1/proyectos/{id}`
- `POST /api/v1/proyectos/{id}/miembros`
- `PUT/DELETE /api/v1/proyectos/{id}/miembros/{usuarioId}`

**Reglas de negocio:** **RN-09**: un proyecto siempre tiene al menos un Product Owner (409).

## Impacto en contrato de API, base de datos o prompts

- **API:** Contratos `ProyectoDto`, `ProyectoDetalleDto`, `MiembroDto`.
- **Base de datos:** Tablas `proyectos` y `miembros_proyecto`.
- **Prompts:** Ninguno.

## Alternativas

- Roles globales de usuario: no sirve, la misma persona puede ser PO en un proyecto y Dev en otro.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `5d00eed` | 50 | 33 | 17 | 0 |
| `fbcb2ce` | 60 | 44 | 16 | 0 |

**Verificación manual en su momento:** De punta a punta con 3 usuarios: permisos por rol (403), proyectos ajenos (404) y RN-09 al quitar o degradar al último PO (409).

**Defectos encontrados y corregidos antes de integrar:**

- Los enums salían como números; se activó `JsonStringEnumConverter` para toda la API.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
