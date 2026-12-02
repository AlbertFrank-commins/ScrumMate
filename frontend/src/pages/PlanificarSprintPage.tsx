import { Link, useParams } from 'react-router-dom'
import type { Historia } from '../api/tipos'
import GuardRol from '../components/auth/GuardRol'
import Badge from '../components/ui/Badge'
import Button from '../components/ui/Button'
import Spinner from '../components/ui/Spinner'
import { useBacklog } from '../hooks/useBacklog'
import { useAgregarHistoriaASprint, useQuitarHistoriaDeSprint, useSprints } from '../hooks/useSprints'
import { formatearFechaCorta } from '../lib/formato'

interface FilaPlanProps {
  historia: Historia
  accion: 'agregar' | 'quitar'
  deshabilitada: boolean
  cargando: boolean
  onAccion: (historiaId: string) => void
}

function FilaPlan({ historia, accion, deshabilitada, cargando, onAccion }: FilaPlanProps) {
  const sinPuntos = historia.puntos === undefined
  const bloqueadaPorRn05 = accion === 'agregar' && sinPuntos

  return (
    <li className="flex items-center gap-3 rounded-lg border border-slate-100 bg-white px-4 py-3 shadow-sm">
      <span className="flex-1 truncate text-sm font-medium text-slate-800">{historia.titulo}</span>
      {sinPuntos ? (
        <Badge texto="Sin estimar" color="advertencia" />
      ) : (
        <span className="flex h-7 w-7 shrink-0 items-center justify-center rounded-full bg-primario-suave text-xs font-bold text-primario">
          {historia.puntos}
        </span>
      )}
      <GuardRol accion="gestionarSprint">
        <Button
          variante={accion === 'agregar' ? 'secundario' : 'texto'}
          className="px-3 py-1"
          disabled={deshabilitada || bloqueadaPorRn05}
          cargando={cargando}
          title={bloqueadaPorRn05 ? 'RN-05: estima la historia antes de agregarla al sprint' : undefined}
          aria-label={`${accion === 'agregar' ? 'Agregar' : 'Quitar'} ${historia.titulo}`}
          onClick={() => onAccion(historia.id)}
        >
          {accion === 'agregar' ? 'Agregar →' : '← Quitar'}
        </Button>
      </GuardRol>
    </li>
  )
}

/**
 * Ruta: /proyectos/:id/sprints/:sprintId/planificar · SM
 * Backlog a la izquierda, sprint a la derecha, puntos comprometidos.
 * Responsable: Eliana (Módulo B).
 */
export default function PlanificarSprintPage() {
  const { id = '', sprintId = '' } = useParams<{ id: string; sprintId: string }>()
  const sprints = useSprints(id)
  const backlog = useBacklog(id)
  const agregar = useAgregarHistoriaASprint(id, sprintId)
  const quitar = useQuitarHistoriaDeSprint(id, sprintId)

  if (sprints.isLoading || backlog.isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Spinner />
      </div>
    )
  }

  const sprint = sprints.data?.find((s) => s.id === sprintId)

  if (sprints.isError || backlog.isError || !sprint) {
    return (
      <div className="rounded-lg border border-peligro bg-red-50 p-6 text-center text-peligro" role="alert">
        No se pudo cargar el sprint.{' '}
        <Link to={`/proyectos/${id}/sprints`} className="font-semibold underline">
          Volver a sprints
        </Link>
      </div>
    )
  }

  const historias = [...(backlog.data ?? [])].sort((a, b) => a.ordenBacklog - b.ordenBacklog)
  const enBacklog = historias.filter((h) => !h.sprintId)
  const enSprint = historias.filter((h) => h.sprintId === sprintId)
  const puntosComprometidos = enSprint.reduce((s, h) => s + (h.puntos ?? 0), 0)
  const editable = sprint.estado !== 'Cerrado'
  const ocupado = agregar.isPending || quitar.isPending

  return (
    <div className="space-y-6">
      <div>
        <Link to={`/proyectos/${id}/sprints`} className="text-sm text-primario hover:underline">
          ← Sprints
        </Link>
        <h2 className="mt-1 text-xl font-bold text-slate-900">Planificar {sprint.nombre}</h2>
        <p className="text-sm text-slate-500">
          {formatearFechaCorta(sprint.fechaInicio)} – {formatearFechaCorta(sprint.fechaFin)}
          {sprint.meta ? ` · ${sprint.meta}` : ''}
        </p>
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        <section aria-labelledby="titulo-backlog" className="rounded-tarjeta bg-slate-50 p-4">
          <h3 id="titulo-backlog" className="mb-3 font-semibold text-slate-700">
            Backlog <span className="text-sm font-normal text-slate-500">({enBacklog.length})</span>
          </h3>
          {enBacklog.length === 0 ? (
            <p className="py-6 text-center text-sm text-slate-500">No quedan historias en el backlog.</p>
          ) : (
            <ul className="space-y-2">
              {enBacklog.map((h) => (
                <FilaPlan
                  key={h.id}
                  historia={h}
                  accion="agregar"
                  deshabilitada={!editable || ocupado}
                  cargando={agregar.isPending && agregar.variables === h.id}
                  onAccion={(hid) => agregar.mutate(hid)}
                />
              ))}
            </ul>
          )}
        </section>

        <section aria-labelledby="titulo-sprint" className="rounded-tarjeta border-2 border-primario/20 bg-white p-4">
          <div className="mb-3 flex items-center justify-between">
            <h3 id="titulo-sprint" className="font-semibold text-slate-700">
              {sprint.nombre}
            </h3>
            <span className="text-sm text-slate-600" aria-live="polite">
              Puntos comprometidos: <strong className="text-primario">{puntosComprometidos}</strong>
            </span>
          </div>
          {enSprint.length === 0 ? (
            <p className="py-6 text-center text-sm text-slate-500">Agrega historias estimadas desde el backlog.</p>
          ) : (
            <ul className="space-y-2">
              {enSprint.map((h) => (
                <FilaPlan
                  key={h.id}
                  historia={h}
                  accion="quitar"
                  deshabilitada={!editable || ocupado}
                  cargando={quitar.isPending && quitar.variables === h.id}
                  onAccion={(hid) => quitar.mutate(hid)}
                />
              ))}
            </ul>
          )}
        </section>
      </div>
    </div>
  )
}
