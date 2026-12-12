# ADR-004: Clean Architecture en 4 proyectos

- **Estado:** Aceptado
- **Fecha:** 2026-11-21 (decisión, en la propuesta del proyecto) · documentado el 2026-12-11
- **Autor:** Albert

## Contexto

El backend reúne reglas de negocio (RN-01 a RN-10), acceso a PostgreSQL, autenticación y la integración con un LLM. Las reglas tenían que probarse sin base de datos ni modelo, la IA tenía que poder sustituirse por un proveedor falso en CI, y la estructura tenía que dejar claro dónde va cada cosa para que el código se pudiera revisar por PR.

## Decisión

Separar el backend en **4 proyectos** con las dependencias apuntando hacia el dominio:

| Proyecto | Depende de | Responsabilidad |
| --- | --- | --- |
| `ScrumMate.Domain` | nada | Entidades y reglas de negocio dentro de sus métodos |
| `ScrumMate.Application` | Domain | Casos de uso (MediatR), validadores (FluentValidation), DTOs e interfaces |
| `ScrumMate.Infrastructure` | Application | EF Core, repositorios, JWT, BCrypt, Ollama |
| `ScrumMate.Api` | Application, Infrastructure | Controladores, middleware de errores, arranque |

Patrones que acompañan la decisión:

- **Un caso de uso por clase** (`CrearSprintHandler`, `CerrarSprintHandler`…), con validación en el pipeline de MediatR.
- **Repository + Unit of Work** por agregado (`IProyectoRepository`, `ISprintRepository`…).
- **DTOs** en todas las respuestas: las entidades nunca salen de la API.
- **Inyección de dependencias:** Application solo conoce interfaces; Infrastructure las implementa.

## Alternativas consideradas

- **Un solo proyecto por capas (carpetas):** más rápido de empezar, pero nada impide que un controlador use EF Core directamente; la regla de dependencias queda en la buena voluntad.
- **Arquitectura por funcionalidad (vertical slices) en un proyecto:** buena para equipos grandes; con un solo dueño del backend aporta menos que separar dominio e infraestructura.
- **Minimal APIs sin capa de aplicación:** menos código, pero las reglas y los permisos quedarían repartidos por los endpoints y serían difíciles de probar.

## Consecuencias

- Las reglas del dominio se prueban sin base ni modelo: 225 pruebas unitarias en ≈1 s, Application con 88,9 % de cobertura ([RFC-A-12](../rfc/RFC-A-12-cobertura-application.md)).
- Cambiar Ollama por otro proveedor, o PostgreSQL por otra base, solo toca Infrastructure.
- Hay más archivos por funcionalidad (comando, handler, validador, DTO); se compensa con una estructura predecible.
- El compilador impide que Domain o Application dependan de Infrastructure, porque los proyectos no se referencian en ese sentido.

## Dónde se aplicó

| Commit | Fecha | Qué hizo |
| --- | --- | --- |
| `5107a37` | 2026-11-26 | Esqueleto con los 4 proyectos y sus referencias |
| `70487e4` | 2026-11-30 | Pipeline de MediatR con `ValidationBehavior` y `ManejoErroresMiddleware` ([RFC-A-01](../rfc/RFC-A-01-base-api-y-base-de-datos.md)) |
| `db7baef` a `85194ca` | 2026-11-30 a 2026-12-03 | Cada funcionalidad como comandos y consultas con su handler y validador (RFC-A-02 a RFC-A-07) |
| `7652b0a` | 2026-12-04 | `StreamValidationBehavior` para el chat en streaming |
| `3fb1868` | 2026-12-10 | Pruebas del pipeline completo con `AddApplication` |
