# Diseño (Módulo B · Eliana)

- Archivo de Figma: https://www.figma.com/design/pO3tPUB71YCgLF0B5Cztdz
- Exporta aquí los PNG de cada pantalla con el nombre `NN-pantalla.png`.
- Componentes base en Figma: TarjetaHistoria, Boton, BarraLateral.

## Capturas de la app para la presentación

Carpeta [`capturas/`](capturas/). Tomadas el 2026-12-11 de la app real (`docker compose up`) con los datos demo recién sembrados, en Chrome a 1440 × 900 (el tablero a 1680 × 900) con densidad 2×.

| Archivo | Qué muestra | Usuario |
| --- | --- | --- |
| `01-tablero-kanban.png` | Tablero del Sprint 2 con las 4 columnas | PO |
| `02-reportes-completo.png` | Reportes: indicadores, burndown, velocidad e historias por estado | PO |
| `03-burndown.png` | Gráfico de burndown (ideal contra real) | PO |
| `04-velocidad.png` | Gráfico de velocidad por sprint | PO |
| `05-ia-historias-backlog.png` | Backlog con 3 historias sugeridas por la IA | PO |
| `06-ia-historias-panel.png` | Panel IA con "Sugerido por IA", Editar, Descartar y Aceptar (RN-10) | PO |
| `07-ia-resumen-sprint.png` | Resumen del sprint generado por la IA | SM |
| `08-ia-chat-asistente.png` | Chat del asistente con la respuesta en streaming ya completa | SM |

Los textos de la IA cambian en cada ejecución (modelo local `qwen2.5:3b`); se eligió la respuesta más fiel a los datos entre 3 intentos.
