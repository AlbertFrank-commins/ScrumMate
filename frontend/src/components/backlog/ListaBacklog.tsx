import {
  DndContext,
  closestCenter,
  KeyboardSensor,
  PointerSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
} from '@dnd-kit/core'
import {
  SortableContext,
  sortableKeyboardCoordinates,
  useSortable,
  verticalListSortingStrategy,
  arrayMove,
} from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'
import type { Epica, Historia } from '../../api/tipos'
import GuardRol from '../auth/GuardRol'
import FilaHistoria from './FilaHistoria'

interface ListaBacklogProps {
  historias: Historia[]
  epicas?: Epica[]
  miembrosNombres?: Record<string, string>
  onReordenar: (ids: string[]) => void
}

function SortableItem({
  historia,
  epicas,
  miembrosNombres,
}: {
  historia: Historia
  epicas?: Epica[]
  miembrosNombres?: Record<string, string>
}) {
  const { attributes, listeners, setNodeRef, transform, transition, isDragging } = useSortable({ id: historia.id })
  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  }
  return (
    <div ref={setNodeRef} style={style} {...attributes} {...listeners}>
      <FilaHistoria historia={historia} epicas={epicas} miembrosNombres={miembrosNombres} />
    </div>
  )
}

function SeccionHistorias({
  titulo,
  historias,
  epicas,
  miembrosNombres,
  sortable,
}: {
  titulo: string
  historias: Historia[]
  epicas?: Epica[]
  miembrosNombres?: Record<string, string>
  sortable: boolean
}) {
  if (historias.length === 0) return null
  return (
    <section>
      <h3 className="mb-2 text-xs font-semibold uppercase tracking-wide text-gray-400">{titulo}</h3>
      <ul className="space-y-2">
        {sortable
          ? historias.map((h) => (
              <SortableItem key={h.id} historia={h} epicas={epicas} miembrosNombres={miembrosNombres} />
            ))
          : historias.map((h) => (
              <FilaHistoria key={h.id} historia={h} epicas={epicas} miembrosNombres={miembrosNombres} />
            ))}
      </ul>
    </section>
  )
}

export default function ListaBacklog({ historias, epicas, miembrosNombres, onReordenar }: ListaBacklogProps) {
  const sensors = useSensors(
    // distance: 5 → un clic abre la historia; el arrastre empieza al mover el mouse (#27)
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } }),
    useSensor(KeyboardSensor, { coordinateGetter: sortableKeyboardCoordinates }),
  )

  const enSprint = historias.filter((h) => h.sprintId)
  const enBacklog = historias.filter((h) => !h.sprintId)

  function handleDragEnd(event: DragEndEvent) {
    const { active, over } = event
    if (!over || active.id === over.id) return
    const oldIndex = enBacklog.findIndex((h) => h.id === active.id)
    const newIndex = enBacklog.findIndex((h) => h.id === over.id)
    if (oldIndex === -1 || newIndex === -1) return
    const reordenado = arrayMove(enBacklog, oldIndex, newIndex)
    onReordenar(reordenado.map((h) => h.id))
  }

  return (
    <div className="space-y-6">
      {/* Historias en sprint activo (no ordenables) */}
      {enSprint.length > 0 && (
        <SeccionHistorias
          titulo="En sprint"
          historias={enSprint}
          epicas={epicas}
          miembrosNombres={miembrosNombres}
          sortable={false}
        />
      )}

      {/* Backlog (solo PO puede reordenar) */}
      <GuardRol accion="priorizarBacklog" fallback={
        <SeccionHistorias
          titulo="Backlog"
          historias={enBacklog}
          epicas={epicas}
          miembrosNombres={miembrosNombres}
          sortable={false}
        />
      }>
        <DndContext sensors={sensors} collisionDetection={closestCenter} onDragEnd={handleDragEnd}>
          <SortableContext items={enBacklog.map((h) => h.id)} strategy={verticalListSortingStrategy}>
            <SeccionHistorias
              titulo="Backlog"
              historias={enBacklog}
              epicas={epicas}
              miembrosNombres={miembrosNombres}
              sortable={true}
            />
          </SortableContext>
        </DndContext>
      </GuardRol>

      {historias.length === 0 && (
        <p className="text-sm text-gray-400 italic text-center py-8">El backlog está vacío.</p>
      )}
    </div>
  )
}
