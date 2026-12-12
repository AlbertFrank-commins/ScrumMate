import { useDraggable, useDroppable } from '@dnd-kit/core'
import { CSS } from '@dnd-kit/utilities'
import type { Columna, Historia } from '../../api/tipos'
import { COLUMNAS_KANBAN } from '../../lib/constantes'
import { pluralizar } from '../../lib/formato'
import TarjetaHistoria from './TarjetaHistoria'

interface TarjetaArrastrableProps {
  historia: Historia
  nombreAsignado?: string
  arrastrable: boolean
  onAbrir?: (historiaId: string) => void
}

function TarjetaArrastrable({ historia, nombreAsignado, arrastrable, onAbrir }: TarjetaArrastrableProps) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: historia.id,
    data: { estado: historia.estado },
    disabled: !arrastrable,
  })

  return (
    <li
      ref={setNodeRef}
      style={{ transform: CSS.Translate.toString(transform), opacity: isDragging ? 0.6 : 1 }}
      className={arrastrable ? 'cursor-grab active:cursor-grabbing' : undefined}
      {...attributes}
      {...listeners}
    >
      <TarjetaHistoria
        historia={historia}
        nombreAsignado={nombreAsignado}
        onClick={onAbrir ? () => onAbrir(historia.id) : undefined}
      />
    </li>
  )
}

interface ColumnaKanbanProps {
  columna: Columna
  miembrosNombres?: Record<string, string>
  arrastrable?: boolean
  onAbrirHistoria?: (historiaId: string) => void
}

/**
 * Columna con título, contador y suma de puntos. Es zona de soltar de @dnd-kit.
 * Responsable: Eliana (Módulo B).
 */
export default function ColumnaKanban({
  columna,
  miembrosNombres = {},
  arrastrable = false,
  onAbrirHistoria,
}: ColumnaKanbanProps) {
  const { setNodeRef, isOver } = useDroppable({ id: columna.estado })
  const config = COLUMNAS_KANBAN.find((c) => c.estado === columna.estado)
  const titulo = config?.titulo ?? columna.estado
  const tituloId = `columna-${columna.estado}`

  return (
    <section
      ref={setNodeRef}
      aria-labelledby={tituloId}
      className={`flex w-72 shrink-0 flex-col rounded-tarjeta bg-slate-100 p-3 transition-colors ${
        isOver ? 'ring-2 ring-primario' : ''
      }`}
      style={{ borderTop: `4px solid ${config?.color ?? '#64748B'}` }}
    >
      <header className="mb-3 flex items-center justify-between">
        <h3 id={tituloId} className="text-sm font-semibold text-slate-700">
          {titulo}{' '}
          <span className="font-normal text-slate-500" aria-label={pluralizar(columna.historias.length, 'historia', 'historias')}>
            ({columna.historias.length})
          </span>
        </h3>
        <span className="text-xs text-slate-500">{columna.puntos} pts</span>
      </header>

      <ul className="flex min-h-24 flex-1 flex-col gap-2">
        {columna.historias.map((h) => (
          <TarjetaArrastrable
            key={h.id}
            historia={h}
            nombreAsignado={h.asignadoAId ? miembrosNombres[h.asignadoAId] : undefined}
            arrastrable={arrastrable}
            onAbrir={onAbrirHistoria}
          />
        ))}
      </ul>
    </section>
  )
}
