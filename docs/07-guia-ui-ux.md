# Guía UI/UX

**Responsable:** Eliana

## Paleta

Tokens configurados en `frontend/tailwind.config.js` y `frontend/src/lib/constantes.ts`:

| Token / Uso | Color Hex | Aplicación |
| --- | --- | --- |
| `primario` | `#4F46E5` | Botones principales, enlaces activos y énfasis |
| `primario-oscuro` | `#4338CA` | Hover de botones principales y texto sobre `primario-suave` |
| `primario-suave` | `#EEF2FF` | Fondos suaves de badges o botones de texto en hover |
| `lateral` | `#1E1B4B` | Fondo de la barra lateral del proyecto |
| `exito` | `#16A34A` | Estados completados, confirmaciones y columna *Hecho* |
| `advertencia` | `#D97706` | Alertas moderadas y columna *En revisión* |
| `peligro` | `#DC2626` | Errores de validación, acciones destructivas y `Toast` de error |
| `fondo` | `#F8FAFC` | Fondo general de la aplicación |
| Columna *Por hacer* | `#64748B` | Encabezado de columna en Kanban |
| Columna *En progreso* | `#0EA5E9` | Encabezado de columna en Kanban |

## Tipografía

- **Familia:** `Inter`, con respaldo `system-ui, sans-serif`.
- **Escala:**
  - Títulos principales de página: `24px` (`text-2xl font-bold`).
  - Títulos de sección o modal: `20px` / `18px` (`text-xl` / `text-lg font-semibold`).
  - Subtítulos y tarjetas: `16px` (`text-base font-semibold`).
  - Texto base, formularios y botones: `14px` (`text-sm`).
  - Metadatos, etiquetas y errores de campo: `12px` (`text-xs`).

## Espaciado

- Sistema basado en múltiplos de **4 px** (`p-4`, `p-6`, `gap-2`, `gap-4`, `mt-6`).
- **Bordes redondeados:** `8px` (`rounded-lg`) para botones, inputs y notificaciones; `10px` (`rounded-tarjeta`) para tarjetas (`Card`) y modales (`Modal`); `9999px` (`rounded-full`) para etiquetas (`Badge`).
- Diseño adaptable a partir de **1024 px**; en pantallas más estrechas el tablero Kanban habilita desplazamiento horizontal.

## Componentes

Los componentes base viven en `frontend/src/components/ui/`:

- `Button`: variantes `primario`, `secundario`, `peligro` y `texto`; muestra `Spinner` y deshabilita interacción cuando `cargando=true`.
- `Input`: etiqueta vinculada por `htmlFor`, compatibilidad con `react-hook-form` (`forwardRef`), borde rojo y mensaje con `role="alert"` si hay error.
- `Card`: contenedor blanco con borde `slate-200`, sombra suave y título opcional.
- `Badge`: píldora de estado con variantes `gris`, `primario`, `exito`, `advertencia`, `peligro` e `ia` (morado).
- `Modal`: diálogo centrado con fondo semitransparente, cierre con tecla `Escape`, clic fuera o botón cerrar.
- `Toast`: notificación flotante para éxito (`role="status"`) y error (`role="alert"`).
- `Spinner`: indicador animado accesible (`role="status"`).

**Regla para contenido generado por IA (RN-10):** toda salida del asistente se identifica visualmente con la etiqueta morada **"Sugerido por IA"** (`Badge` color `ia`) y nunca se persiste sin que el usuario pulse **Aceptar**.

## Estados (cargando, vacío, error, éxito)

Todas las pantallas deben contemplar explícitamente los cuatro estados:

1. **Cargando:** mostrar `Spinner` descriptivo o botones en estado `cargando` para evitar envíos duplicados.
2. **Vacío:** mostrar un mensaje claro con la acción principal disponible (por ejemplo, crear el primer proyecto o historia).
3. **Error:** mostrar alerta legible (`role="alert"`) o `Toast` con el `title`/`detail` del `ProblemDetails` de la API y opción de reintentar cuando aplique.
4. **Éxito:** actualizar la caché de TanStack Query y confirmar al usuario mediante transición de vista o `Toast`.

## Accesibilidad

- Contraste mínimo nivel **AA** en textos, etiquetas y botones.
- Navegación completa por teclado en formularios y modales (foco visible con `focus:ring-2` y cierre con `Escape`).
- `aria-label` en todos los botones de icono sin texto visible (ej. cerrar modal o notificación).
- Atributos semánticos: `role="dialog"` y `aria-modal="true"` en `Modal`, `aria-invalid` / `aria-describedby` en `Input`, `role="status"` y `role="alert"` en `Spinner`, `Toast` y mensajes de error.

## Mockups

- Archivo de referencia en Figma: https://www.figma.com/design/pO3tPUB71YCgLF0B5Cztdz
- Convención de exportes en el repositorio: carpeta `design/` con formato `NN-pantalla.png` (ej. `01-login.png`, `02-backlog.png`, `03-tablero.png`).
