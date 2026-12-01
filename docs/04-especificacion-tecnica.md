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

> TODO (Albert): resto de endpoints a medida que se implementen.

## Flujo de la IA

> TODO (Albert)

## Seguridad

> TODO (Albert)

## Configuración

> TODO (Albert)
