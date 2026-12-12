# RFC-A-02: Registro, inicio de sesión y usuario actual

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A, B
- **Estado:** Aprobado (retroactivo: el cambio ya está integrado en `develop` y en `main`)
- **Fecha del cambio:** 2026-11-30 · **RFC redactado:** 2026-12-09
- **Commits:** `db7baef` feat(auth): registro, inicio de sesión y usuario actual
- **Integración en `develop`:** merge `550e89c (PR #4)` · incluido en las versiones `v0.1.0` y `v0.2.0`

> Este RFC se redactó después de integrar el cambio, para cumplir la norma de un RFC por cambio. No modifica ningún commit: documenta lo que ya está en la línea base.

## Problema

Sin cuentas no hay roles ni permisos: el resto de reglas (RN-02, RN-03, RN-09) dependen de saber quién hace cada petición.

## Propuesta

| Pieza | Qué hace |
| --- | --- |
| Dominio | `Usuario` con nombre (≤100) y correo normalizado en minúsculas (≤150). |
| Registro | Contraseña de 8 a 72 caracteres con al menos una letra y un número; se guarda con BCrypt (factor 11). |
| Sesión | `JwtService` devuelve `{ token, expiraEn, usuario }`; el secreto exige 32 caracteres o más. |
| Usuario actual | `GET /auth/yo` lee el claim `sub`. |

**Endpoints:**

- `POST /api/v1/auth/registro` → 201
- `POST /api/v1/auth/login` → 200 / 401
- `GET /api/v1/auth/yo` → 200 / 401

**Reglas de negocio:** Correo único (409 si ya existe).

## Impacto en contrato de API, base de datos o prompts

- **API:** Nuevo contrato `SesionDto`; el frontend guarda `token` y `expiraEn`.
- **Base de datos:** Usa la tabla `usuarios` del esquema inicial.
- **Prompts:** Ninguno.

## Alternativas

- Identity de ASP.NET: más pesado de lo necesario para tres roles por proyecto.
- Cookies de sesión: el JWT simplifica el frontend separado y Kubernetes.

## Evidencia de pruebas

Pruebas automáticas vueltas a ejecutar el 2026-12-09 sobre el commit exacto, sin cambios (ver `docs/12-log-pruebas.md`):

| Commit | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| `db7baef` | 39 | 20 | 19 | 0 |

**Verificación manual en su momento:** De punta a punta contra PostgreSQL: registro, login, `/yo`, correo duplicado (409), credenciales malas (401) y datos inválidos (400).

**Defectos encontrados y corregidos antes de integrar:**

- Los 400 no incluían `errors`: se serializa el tipo real del problema.
- El log marcaba 500 en respuestas 409/401: se ordenó el middleware de log antes del de errores.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [x] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
