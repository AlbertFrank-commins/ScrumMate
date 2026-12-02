import { useParams } from 'react-router-dom'
import ChatAsistente from '../components/ia/ChatAsistente'
import { useBacklog } from '../hooks/useBacklog'
import { useProyecto } from '../hooks/useProyectos'
import { useSprints } from '../hooks/useSprints'

function Dato({ etiqueta, valor }: { etiqueta: string; valor: string }) {
  return (
    <div>
      <dt className="text-xs text-slate-500">{etiqueta}</dt>
      <dd className="text-sm font-medium text-slate-800">{valor}</dd>
    </div>
  )
}

/**
 * Ruta: /proyectos/:id/asistente · Miembro
 * ChatAsistente y panel de contexto de la IA.
 * Responsable: Eliana (Módulo B).
 */
export default function AsistentePage() {
  const { id = '' } = useParams<{ id: string }>()
  const { data: proyecto } = useProyecto(id)
  const { data: sprints } = useSprints(id)
  const { data: historias } = useBacklog(id)
  const activo = sprints?.find((s) => s.estado === 'Activo')
  const enBacklog = (historias ?? []).filter((h) => !h.sprintId).length

  return (
    <div className="space-y-4">
      <div>
        <h2 className="text-xl font-bold text-slate-900">Asistente IA</h2>
        <p className="text-sm text-slate-500">
          Las respuestas son sugerencias de un modelo local; revísalas antes de tomar decisiones.
        </p>
      </div>

      <div className="flex flex-col gap-6 lg:flex-row">
        <div className="min-w-0 flex-1">
          <ChatAsistente proyectoId={id} />
        </div>

        <aside aria-labelledby="titulo-contexto" className="w-full shrink-0 rounded-tarjeta border border-slate-200 bg-white p-4 shadow-sm lg:w-72">
          <h3 id="titulo-contexto" className="font-semibold text-slate-800">
            Contexto que usa la IA
          </h3>
          <dl className="mt-3 space-y-3">
            <Dato etiqueta="Proyecto" valor={proyecto?.nombre ?? '—'} />
            <Dato etiqueta="Miembros" valor={String(proyecto?.miembros.length ?? 0)} />
            <Dato etiqueta="Sprint activo" valor={activo ? activo.nombre : 'Ninguno'} />
            {activo && (
              <Dato
                etiqueta="Puntos del sprint"
                valor={`${activo.puntosCompletados} de ${activo.puntosComprometidos} completados`}
              />
            )}
            <Dato etiqueta="Historias en el backlog" valor={String(enBacklog)} />
          </dl>
        </aside>
      </div>
    </div>
  )
}
