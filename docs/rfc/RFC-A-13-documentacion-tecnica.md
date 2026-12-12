# RFC-A-13: Especificación técnica y diseño de base de datos completos

- **Autor:** Albert (Módulo A)
- **Módulos afectados:** A (lectura útil para B y C)
- **Estado:** En discusión (se aprueba con el PR)
- **Fecha del cambio:** 2026-12-11
- **Commits:** `docs(api): especificación técnica y diseño de base de datos` (el hash queda en el PR)

## Problema

La Semana 4 pide documentación técnica completa. `docs/04-especificacion-tecnica.md` tenía todos los endpoints, pero cuatro secciones en `TODO` (Arquitectura y capas, Flujo de la IA, Seguridad, Configuración). `docs/05-base-de-datos.md` estaba entero en `TODO`.

## Propuesta

| Documento | Sección | Contenido |
| --- | --- | --- |
| 04 | Arquitectura y capas | Diagrama Mermaid de las 4 capas y sus dependencias, qué contiene cada proyecto, recorrido de una petición y tabla excepción → código HTTP. |
| 04 | Flujo de la IA | Diagrama de secuencia (plantilla → Ollama → validación → reintento → sugerencia pendiente → aceptar) y tabla de las piezas que intervienen. |
| 04 | Seguridad | JWT, BCrypt, autorización por rol en cada handler, validación de entradas, errores, CORS, secretos, IA local y datos demo. |
| 04 | Configuración | Las 12 claves de configuración con su valor por defecto y su uso, y cómo se pisan entre `appsettings` y variables de entorno. |
| 04 | Corrección | `/health/ready` ahora menciona `postgres` y el 503 (cambio de RFC-A-10); se quita el `TODO` de endpoints (están los 43). |
| 05 | Diagrama ER | Las 9 tablas y sus relaciones en Mermaid. |
| 05 | Diccionario de datos | Cada columna con tipo, si admite nulo y su significado, incluidos los valores de los enums. |
| 05 | Índices y restricciones | Los 14 índices y los 3 checks del esquema, y el comportamiento de cada borrado en cascada. |
| 05 | Política de migraciones | Las 3 migraciones, cómo se crean, que nunca se editan una vez fusionadas y cómo se aplican en cada entorno. |

El diccionario y la tabla de índices se comprobaron contra `AppDbContextModelSnapshot.cs` con un script: no falta ninguna columna, índice ni check.

## Hallazgo para el Módulo C

Al documentar la política de migraciones apareció un hueco: la API solo aplica migraciones en `Development`, y `k8s/` no define `ASPNETCORE_ENVIRONMENT`, así que en kind arranca en `Production` y **la base quedaría sin tablas**. Queda anotado en el doc 05; hay que resolverlo antes del despliegue en kind (doc 09 y `cd-staging`). Este RFC no cambia código.

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo documentación.

## Alternativas

- Generar el diccionario con una herramienta externa (SchemaSpy, dbdocs): añade una dependencia y otra salida que mantener; el Markdown en `/docs` se revisa en el mismo PR que el cambio del modelo.
- Diagramas como imágenes: no se pueden revisar en un diff. Mermaid se ve en GitHub y se edita como texto.

## Evidencia de pruebas

Ejecutado el 2026-12-11 (ver `docs/12-log-pruebas.md`, sección 5):

| Proyecto | Pruebas | Aprobadas | Pendientes (skip) | Fallidas |
| --- | --- | --- | --- | --- |
| ScrumMate.UnitTests | 225 | 225 | 0 | 0 |
| ScrumMate.IntegrationTests | 31 | 31 | 0 | 0 |

**Verificación manual:**
- Diccionario e índices contra el modelo de EF Core: 9 tablas, 0 columnas ni índices faltantes.
- Los 5 enlaces internos nuevos (`adr/…`, `rfc/…`) existen; el workflow `docs` los vuelve a comprobar en el PR.
- No queda ningún `TODO` en los docs 04 y 05.

**Defectos encontrados:** ninguno en el código. Un hueco de despliegue para el Módulo C (arriba).

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR que agrega este RFC._
