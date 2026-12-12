# RFC-B-03: Un clic en el backlog abre la historia (defecto #27)

- **Autor:** Albert, en apoyo al Módulo B (Eliana revisa y vota)
- **Módulos afectados:** B (C: la prueba E2E-02 vuelve a usar el clic)
- **Estado:** Integrado en `develop`; voto final en [RFC-A-18](RFC-A-18-cierre-version-1-0-0.md)
- **Fecha del cambio:** 2026-12-12
- **Commits:** `fix(web): abrir la historia del backlog con un clic` en la rama `fix/27-clic-backlog` (el hash queda en el PR)

## Problema

La prueba E2E-02 del Módulo C encontró el defecto [#27](https://github.com/AlbertFrank-commins/ScrumMate/issues/27): en el backlog, un clic del mouse sobre una historia **no abre su detalle**. `ListaBacklog.tsx` registraba `useSensor(PointerSensor)` sin distancia mínima, así que `@dnd-kit` tomaba el clic como el inicio de un arrastre y el `onClick` de la fila no navegaba. Solo se podía abrir con Enter, y la E2E-02 usaba Enter como solución temporal.

## Propuesta

| Archivo | Cambio |
| --- | --- |
| `frontend/src/components/backlog/ListaBacklog.tsx` | `useSensor(PointerSensor, { activationConstraint: { distance: 5 } })`: el arrastre empieza al mover el mouse 5 px, igual que en el tablero Kanban (`TableroKanban.tsx`) |
| `frontend/src/components/backlog/ListaBacklog.test.tsx` (nuevo) | Comprueba que el sensor del mouse se registra con esa distancia |
| `e2e/tests/02-backlog.spec.ts` | Vuelve a abrir el detalle con un clic, como un usuario real, en lugar de Enter |

Reordenar el backlog arrastrando sigue funcionando: basta con mover el mouse más de 5 px.

## Impacto en contrato de API, base de datos o prompts

Ninguno: solo frontend y una prueba E2E.

## Alternativas

- **Un asa de arrastre separada (ícono ⋮⋮):** también resuelve el clic, pero cambia el diseño de la fila y la guía UI/UX.
- **Retraso en vez de distancia (`delay`):** obliga a mantener pulsado para arrastrar y se siente lento; el tablero ya usa `distance`.

## Evidencia de pruebas

Ejecutado el 2026-12-12 sobre `develop` en `11f5513`:

| Prueba | Resultado |
| --- | --- |
| Frontend (Vitest) | 100 ✅ en 25 archivos (1 nueva) · 0 ❌ |
| Build (`npm run build`) y lint | Sin errores |
| `ListaBacklog.test.tsx` **sin** la corrección | ❌ falla (comprobado que detecta el defecto) |
| `ListaBacklog.test.tsx` **con** la corrección | ✅ |

**Por qué la prueba unitaria revisa la configuración:** jsdom no simula los eventos de puntero que usa `@dnd-kit`, y una prueba de clic pasaba igual con el defecto. El comportamiento real en el navegador lo prueba **E2E-02** con Playwright, que ahora hace clic.

**Verificación pendiente:** ejecutar el workflow `E2E` (Actions → E2E → Run workflow) sobre la rama y comprobar en la app que un clic abre la historia y que arrastrar sigue reordenando.

## Votación del equipo

- [x] Albert
- [ ] Eliana
- [ ] Ezequiel

_Eliana y Ezequiel marcan su casilla al aprobar el PR._
