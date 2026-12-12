import type { Announcements, ScreenReaderInstructions, UniqueIdentifier } from '@dnd-kit/core'
import type { Tablero } from '../api/tipos'
import { COLUMNAS_KANBAN } from './constantes'

/** Instrucciones que lee el lector de pantalla al enfocar una tarjeta arrastrable. */
export const INSTRUCCIONES_KANBAN: ScreenReaderInstructions = {
  draggable:
    'Para mover la historia, presiona Espacio o Enter. Usa las flechas para elegir otra columna, ' +
    'Espacio o Enter para soltarla y Escape para cancelar.',
}

/**
 * Anuncios en español para el arrastre del tablero, con el título de la historia
 * y el nombre de la columna (dnd-kit trae por defecto textos en inglés con el id interno).
 */
export function crearAnunciosKanban(tablero: Tablero): Announcements {
  const titulos = new Map<string, string>()
  tablero.columnas.forEach((c) => c.historias.forEach((h) => titulos.set(h.id, h.titulo)))

  const historia = (id: UniqueIdentifier) => `«${titulos.get(String(id)) ?? 'la historia'}»`
  const columna = (id: UniqueIdentifier) =>
    COLUMNAS_KANBAN.find((c) => c.estado === String(id))?.titulo ?? 'esa columna'

  return {
    onDragStart: ({ active }) => `Tomaste la historia ${historia(active.id)}.`,
    onDragOver: ({ active, over }) =>
      over
        ? `La historia ${historia(active.id)} está sobre la columna ${columna(over.id)}.`
        : `La historia ${historia(active.id)} no está sobre ninguna columna.`,
    onDragEnd: ({ active, over }) =>
      over
        ? `Soltaste la historia ${historia(active.id)} en la columna ${columna(over.id)}.`
        : `Soltaste la historia ${historia(active.id)} fuera del tablero; no se movió.`,
    onDragCancel: ({ active }) => `Cancelaste el movimiento de la historia ${historia(active.id)}.`,
  }
}
