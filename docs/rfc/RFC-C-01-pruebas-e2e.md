# RFC-C-01: Pruebas E2E con Playwright (E2E-01 a E2E-06)

- **Autor:** Ezequiel (Módulo C)
- **Módulos afectados:** C (prueba los flujos de A y B sin modificarlos)
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-05 (E2E-01 y E2E-02) y 2026-12-10 (E2E-03 a E2E-06)
- **Commits:** `b11f254` (E2E-01 y 02) · `1890067` (E2E-03 a 06) · `ffc1d35` y `dba8531` (correcciones tras ejecutar en CI)

## Problema

Las 6 pruebas de `e2e/tests/` eran `test.fixme`: el workflow E2E terminaba en verde sin probar ningún flujo. Las pruebas unitarias de A y B comprueban cada pieza por separado, pero nada comprobaba que la aplicación completa (web → Nginx → API → PostgreSQL) funcione como la usa una persona.

## Propuesta

Implementar los 6 escenarios del plan de pruebas (`docs/08-plan-pruebas.md`) con Playwright, contra la aplicación levantada con Docker Compose.

| ID | Escenario | Qué comprueba |
| --- | --- | --- |
| E2E-01 | Registro e inicio de sesión | Registro, cierre de sesión, ruta protegida y error con contraseña incorrecta |
| E2E-02 | Proyecto y backlog | Crear proyecto, 3 historias y estimarlas con 3, 5 y 8 (RN-04) |
| E2E-03 | Ciclo de sprint | Crear y planificar sprint, iniciarlo, arrastrar una historia por el Kanban hasta Hecho (RN-07) y cerrarlo (RN-06) |
| E2E-04 | Regla de negocio | Iniciar un segundo sprint con otro activo muestra el error de RN-01 |
| E2E-05 | Asistente IA | Generar historias desde una idea, aceptar una y verla en el backlog (RN-10). Se omite sola si el modelo no está descargado |
| E2E-06 | Permisos | Un Desarrollador no ve crear historia, nuevo sprint, planificar, iniciar ni configuración |

**Decisiones de diseño:**

- Cada prueba crea **sus propios usuarios y proyecto** con un correo único: no depende del orden ni de datos demo.
- El escenario se prepara por la **API** (`e2e/helpers.ts`) y la acción que se prueba se hace por la **pantalla**, como un usuario.
- Los selectores usan roles y textos accesibles (`getByRole`, `getByLabel`), no clases CSS.

## Impacto en contrato de API, base de datos o prompts

- **API:** Ninguno (solo se consume).
- **Base de datos:** Ninguno. Las pruebas crean datos con correos `@scrummate.test`.
- **Prompts:** Ninguno.

## Alternativas

- **Cypress:** similar, pero Playwright ya estaba en el esqueleto y soporta varios navegadores sin plugins.
- **Usar los datos demo del commit 14 de Albert:** las pruebas quedarían atadas a esos datos; crear datos propios las hace independientes.
- **Probar solo por la API:** no detectaría errores de la interfaz (botones ocultos, permisos, arrastrar y soltar).

## Evidencia de pruebas

| Ejecución | Commit | Resultado |
| --- | --- | --- |
| [E2E #16](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48922326688) | `0c57909` | 3 ✅ · 3 ❌ · 1 ⏸ (selectores ambiguos) |
| [E2E #17](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48922805168) | `ffc1d35` | 5 ✅ · 1 ❌ · 1 ⏸ (defecto real en el backlog, issue #27) |
| [E2E #18](https://github.com/AlbertFrank-commins/ScrumMate/actions/runs/48923163698) | `dba8531` | **6 ✅ · 0 ❌ · 1 ⏸** |

E2E-05 se omite en el CI porque el modelo de IA no se descarga (2 GB). Detalle en la sección 3 de `docs/12-log-pruebas.md`.

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [x] Ezequiel
