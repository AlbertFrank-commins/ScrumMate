import { Link } from 'react-router-dom'
import type { EstadoSprint, Sprint } from '../../api/tipos'
import { formatearFechaCorta } from '../../lib/formato'
import GuardRol from '../auth/GuardRol'
import Badge from '../ui/Badge'
import Button from '../ui/Button'

const COLOR_ESTADO: Record<EstadoSprint, 'primario' | 'exito' | 'gris'> = {
  Planificado: 'primario',
  Activo: 'exito',
  Cerrado: 'gris',
}

interface TarjetaSprintProps {
  sprint: Sprint
  proyectoId: string
  onIniciar?: (sprintId: string) => void
  iniciando?: boolean
}

/**
 * Resumen de un sprint: estado, fechas, meta y avance en puntos.
 * Responsable: Eliana (Módulo B).
 */
export default function TarjetaSprint({ sprint, proyectoId, onIniciar, iniciando }: TarjetaSprintProps) {
  const avance =
    sprint.puntosComprometidos > 0
      ? Math.round((sprint.puntosCompletados / sprint.puntosComprometidos) * 100)
      : 0

  return (
    <article
      aria-label={sprint.nombre}
      className="rounded-tarjeta border border-slate-200 bg-white p-5 shadow-sm"
    >
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <h3 className="text-base font-semibold text-slate-900">{sprint.nombre}</h3>
          <p className="text-xs text-slate-500">
            {formatearFechaCorta(sprint.fechaInicio)} – {formatearFechaCorta(sprint.fechaFin)}
          </p>
        </div>
        <Badge texto={sprint.estado} color={COLOR_ESTADO[sprint.estado]} />
      </div>

      {sprint.meta && <p className="mt-3 text-sm text-slate-600">{sprint.meta}</p>}

      <div className="mt-4">
        <div className="mb-1 flex justify-between text-xs text-slate-500">
          <span>Puntos completados</span>
          <span>
            {sprint.puntosCompletados} / {sprint.puntosComprometidos}
          </span>
        </div>
        <div
          className="h-2 rounded-full bg-slate-100"
          role="progressbar"
          aria-label={`Avance de ${sprint.nombre}`}
          aria-valuemin={0}
          aria-valuemax={100}
          aria-valuenow={avance}
        >
          <div className="h-2 rounded-full bg-exito" style={{ width: `${avance}%` }} />
        </div>
      </div>

      <div className="mt-4 flex flex-wrap justify-end gap-2">
        {sprint.estado === 'Activo' && (
          <Link
            to={`/proyectos/${proyectoId}/tablero`}
            className="rounded-lg px-3 py-1.5 text-sm font-semibold text-primario hover:bg-primario-suave"
          >
            Ver tablero
          </Link>
        )}
        {sprint.estado === 'Planificado' && (
          <GuardRol accion="gestionarSprint">
            <Link
              to={`/proyectos/${proyectoId}/sprints/${sprint.id}/planificar`}
              className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Planificar
            </Link>
            <Button onClick={() => onIniciar?.(sprint.id)} cargando={iniciando} className="px-3 py-1.5">
              Iniciar
            </Button>
          </GuardRol>
        )}
      </div>
    </article>
  )
}
