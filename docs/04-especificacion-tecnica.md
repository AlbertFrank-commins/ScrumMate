# Especificación técnica

**Responsable:** Albert

## Arquitectura y capas

> TODO (Albert)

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

> TODO (Albert): resto de endpoints a medida que se implementen.

## Flujo de la IA

> TODO (Albert)

## Seguridad

> TODO (Albert)

## Configuración

> TODO (Albert)
