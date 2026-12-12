# RFC-B-02: Correcciones del frontend encontradas en la prueba manual

- **Autor:** Eliana (Módulo B)
- **Módulos afectados:** B
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-11
- **Commit:** `fix(web): corregir los defectos B-01 a B-06 de la prueba manual` (el hash queda en el PR)

## Problema

La prueba manual con los usuarios demo (`docs/12-log-pruebas.md`, sección 2.1) encontró 6 defectos del frontend. Ninguno bloquea la demo, pero varios se notan en la presentación:

| ID | Defecto |
| --- | --- |
| B-01 | Los `Toast` no se cerraban solos: se acumulaban y el error de login seguía visible después de entrar |
| B-02 | SM y Dev veían el formulario "Agregar criterio", pero la API responde 403 (RN-02) |
| B-03 | El anuncio para lectores de pantalla al arrastrar en el tablero estaba en inglés y con el id interno |
| B-04 | Con unos 800 px de ancho, el título de las historias del backlog desaparecía |
| B-05 | La tabla accesible del burndown mostraba `19.38` (punto decimal, sin redondear) |
| B-06 | Plural fijo: "1 historias", "1 sprint(s) cerrado(s)" |

## Propuesta

| Defecto | Archivo | Cambio |
| --- | --- | --- |
| B-01 | `store/toastStore.ts`, `pages/LoginPage.tsx` | Cada aviso se cierra solo (éxito 5 s, error 8 s); como máximo 3 a la vez; al entrar se limpian los avisos del intento fallido |
| B-02 | `lib/permisos.ts`, `components/backlog/EditorCriterios.tsx`, `pages/HistoriaDetallePage.tsx` | Acción nueva `agregarCriterio` (solo PO). El formulario se oculta a SM y Dev; marcar criterios sigue disponible para todos, como permite la API |
| B-03 | `lib/anunciosKanban.ts`, `components/kanban/TableroKanban.tsx` | Instrucciones y anuncios de `@dnd-kit` en español con el título de la historia y el nombre de la columna |
| B-04 | `pages/BacklogPage.tsx`, `components/backlog/FilaHistoria.tsx` | Bajo 1280 px el panel IA pasa debajo de la lista; el título tiene un ancho mínimo y la etiqueta de épica se recorta (y se oculta en pantallas de teléfono) |
| B-05 | `lib/formato.ts`, `components/reportes/GraficoBurndown.tsx` | `formatearPuntos`: formato español con un decimal como máximo (`19,4`), en la tabla y en el tooltip |
| B-06 | `lib/formato.ts`, `ReportesPage`, `PanelIaHistorias`, `ColumnaKanban` | `pluralizar(cantidad, singular, plural)` |

## Impacto en contrato de API, base de datos o prompts

Ninguno. Solo cambia la interfaz; la API sigue validando los permisos (B-02 solo evita mostrar un botón que siempre falla).

## Alternativas

- **B-01, dejar los avisos fijos y que el usuario los cierre:** es lo que había y la prueba mostró que se acumulan.
- **B-04, achicar el panel IA:** a 800 px seguía sin espacio para el título; moverlo debajo resuelve todos los anchos.
- **B-05, usar `toFixed(1)`:** deja el punto decimal en una interfaz en español.

## Evidencia de pruebas

Ejecutado el 2026-12-11 (ver `docs/12-log-pruebas.md`, sección 5):

| Verificación | Comando | Resultado |
| --- | --- | --- |
| Pruebas (Vitest + RTL + MSW) | `npm test` | 99 de 99 aprobadas en 24 archivos (11 nuevas), 0 fallidas |
| Tipos y build | `npm run build` (`tsc -b` + Vite) | Sin errores |
| Lint | `npm run lint` | Sin errores ni advertencias |

Pruebas nuevas: `store/toastStore.test.ts` (cierre automático, duración de errores, máximo de 3, limpiar), `lib/anunciosKanban.test.ts`, el caso sin permiso en `EditorCriterios.test.tsx`, `agregarCriterio` en `permisos.test.ts` y `formatearPuntos` / `pluralizar` en `formato.test.ts`.

**Verificación manual** en la app con Docker Compose (web reconstruida):
- B-01: tras un login fallido y uno correcto no queda ningún aviso; un error desaparece a los 8 s.
- B-02: como SM, la historia muestra los criterios sin el formulario.
- B-03: al tomar una tarjeta con el teclado se anuncia «La historia «Generar historias con IA» está sobre la columna En progreso.»
- B-04: a 800 px los títulos se ven (recortados con `…` y el texto completo al pasar el mouse) y el panel IA queda debajo.
- B-05 y B-06: la tabla muestra `19,4`; Reportes dice "1 historia" y "1 sprint cerrado".

**Defectos encontrados:** ninguno nuevo. A-01 (estimación con IA) sigue abierto en el Módulo A.

## Votación del equipo

- [ ] Albert
- [x] Eliana
- [ ] Ezequiel

_Albert y Ezequiel marcan su casilla al aprobar el PR; con los tres votos el estado pasa a "Aprobado"._
