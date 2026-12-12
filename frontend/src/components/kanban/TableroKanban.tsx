import {
  DndContext,
  KeyboardSensor,
  PointerSensor,
  closestCorners,
  useSensor,
  useSensors,
  type DragEndEvent,
} from '@dnd-kit/core'
import { useMemo } from 'react'
import type { EstadoHistoria, Tablero } from '../../api/tipos'
import { crearAnunciosKanban, INSTRUCCIONES_KANBAN } from '../../lib/anunciosKanban'
import { COLUMNAS_KANBAN } from '../../lib/constantes'
import ColumnaKanban from './ColumnaKanban'

interface TableroKanbanProps {
  tablero: Tablero
  onMover: (historiaId: string, estado: EstadoHistoria) => void
  miembrosNombres?: Record<string, string>
  puedeMover?: boolean
  onAbrirHistoria?: (historiaId: string) => void
}

/** Ids de columna válidos como destino de un arrastre. */
const ESTADOS = new Set<string>(COLUMNAS_KANBAN.map((c) => c.estado))

/**
 * Tablero con 4 columnas y arrastrar y soltar.
 * Solo avisa el movimiento con `onMover`; la reversión ante un 409 la hace `useMoverHistoria`.
 * Responsable: Eliana (Módulo B).
 */
export default function TableroKanban({
  tablero,
  onMover,
  miembrosNombres,
  puedeMover = true,
  onAbrirHistoria,
}: TableroKanbanProps) {
  const sensores = useSensors(
    // La distancia mínima permite que un clic abra la historia sin iniciar el arrastre.
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } }),
    useSensor(KeyboardSensor),
  )

  const accesibilidad = useMemo(
    () => ({ announcements: crearAnunciosKanban(tablero), screenReaderInstructions: INSTRUCCIONES_KANBAN }),
    [tablero],
  )

  function handleDragEnd({ active, over }: DragEndEvent) {
    if (!over || !ESTADOS.has(String(over.id))) return
    const destino = over.id as EstadoHistoria
    const origen = active.data.current?.estado as EstadoHistoria | undefined
    if (origen !== destino) onMover(String(active.id), destino)
  }

  // Siempre en el orden de COLUMNAS_KANBAN aunque la API devuelva otro orden.
  const columnas = COLUMNAS_KANBAN.map(
    ({ estado }) =>
      tablero.columnas.find((c) => c.estado === estado) ?? { estado, puntos: 0, historias: [] },
  )

  return (
    <DndContext
      sensors={sensores}
      collisionDetection={closestCorners}
      onDragEnd={handleDragEnd}
      accessibility={accesibilidad}
    >
      <div className="flex gap-4 overflow-x-auto pb-4" aria-label="Tablero Kanban">
        {columnas.map((columna) => (
          <ColumnaKanban
            key={columna.estado}
            columna={columna}
            miembrosNombres={miembrosNombres}
            arrastrable={puedeMover}
            onAbrirHistoria={onAbrirHistoria}
          />
        ))}
      </div>
    </DndContext>
  )
}
