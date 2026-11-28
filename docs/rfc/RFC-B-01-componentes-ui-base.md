# RFC-B-01: Componentes UI base, formato y permisos de interfaz

- **Autor:** Eliana (Módulo B)
- **Módulos afectados:** B
- **Estado:** En discusión
- **Fecha:** 2026-11-28
- **Commit:** `feat(web): implementar componentes UI base, formato y permisos` (rama `feature/modulo-b-frontend`)

## Problema

Todas las pantallas necesitan los mismos botones, campos, modales, avisos y estados de carga. Sin una base común, cada pantalla repetiría estilos y la guía UI/UX (colores, bordes de 8 px, contraste AA) no se cumpliría de forma pareja. Además, la interfaz debe ocultar acciones según el rol sin duplicar esa lógica en cada pantalla.

## Propuesta

- Crear en `frontend/src/components/ui/` los componentes `Button`, `Input`, `Modal`, `Badge`, `Card`, `Toast` y `Spinner`, con variantes y atributos de accesibilidad (`aria-label`, `role="status"`, cierre con Esc).
- Crear `lib/formato.ts` (fecha corta e iniciales) y `lib/permisos.ts` con `puede(rol, accion)`, que refleja RN-02 y RN-03 solo para mostrar u ocultar botones.
- Cubrir los tres con pruebas de Vitest.

## Impacto en contrato de API, base de datos o prompts

Ninguno. `permisos.ts` no reemplaza la validación del backend: la regla real sigue en la API (Módulo A).

## Alternativas

- **shadcn/ui:** permitido por el manual, pero agrega dependencias de Radix que hoy no se necesitan.
- **Validar permisos solo en el backend:** la interfaz mostraría botones que siempre fallan con 403.

## Votación del equipo

- [ ] Albert
- [ ] Eliana
- [ ] Ezequiel
