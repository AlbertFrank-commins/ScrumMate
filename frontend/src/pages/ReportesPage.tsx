import { useState } from 'react'
import { useParams } from 'react-router-dom'
import ResumenSprintIa from '../components/ia/ResumenSprintIa'
import GraficoBurndown from '../components/reportes/GraficoBurndown'
import GraficoVelocidad from '../components/reportes/GraficoVelocidad'
import Spinner from '../components/ui/Spinner'
import { useBurndown, useVelocidad } from '../hooks/useReportes'
import { useSprints } from '../hooks/useSprints'
import { useTablero } from '../hooks/useTablero'
import { COLUMNAS_KANBAN } from '../lib/constantes'
import { pluralizar } from '../lib/formato'

function Cargando() {
  return (
    <div className="flex h-40 items-center justify-center">
      <Spinner />
    </div>
  )
}

function ErrorCarga({ texto }: { texto: string }) {
  return (
    <p role="alert" className="py-6 text-center text-sm text-peligro">
      {texto}
    </p>
  )
}

function Indicador({ titulo, valor, detalle }: { titulo: string; valor: string; detalle?: string }) {
  return (
    <div className="rounded-tarjeta border border-slate-200 bg-white p-4 shadow-sm">
      <p className="text-xs font-medium uppercase tracking-wide text-slate-500">{titulo}</p>
      <p className="mt-1 text-2xl font-bold text-slate-900">{valor}</p>
      {detalle && <p className="text-xs text-slate-500">{detalle}</p>}
    </div>
  )
}

function Panel({ titulo, children, accion }: { titulo: string; children: React.ReactNode; accion?: React.ReactNode }) {
  const id = `panel-${titulo.toLowerCase().replace(/\s+/g, '-')}`
  return (
    <section aria-labelledby={id} className="rounded-tarjeta border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-3 flex items-center justify-between gap-3">
        <h3 id={id} className="font-semibold text-slate-800">
          {titulo}
        </h3>
        {accion}
      </div>
      {children}
    </section>
  )
}

/**
 * Ruta: /proyectos/:id/reportes · Miembro
 * Indicadores, burndown, velocidad, historias por estado y ResumenSprintIa.
 * Responsable: Eliana (Módulo B).
 */
export default function ReportesPage() {
  const { id = '' } = useParams<{ id: string }>()
  const sprints = useSprints(id)
  const velocidad = useVelocidad(id)
  const [sprintElegido, setSprintElegido] = useState<string | null>(null)

  // Solo los sprints iniciados tienen burndown: el activo primero, luego los cerrados más recientes.
  const conDatos = [...(sprints.data ?? [])]
    .filter((s) => s.estado !== 'Planificado')
    .sort((a, b) => (a.estado === 'Activo' ? -1 : b.estado === 'Activo' ? 1 : b.fechaInicio.localeCompare(a.fechaInicio)))
  const sprint = conDatos.find((s) => s.id === sprintElegido) ?? conDatos[0]

  const burndown = useBurndown(sprint?.id ?? '')
  const tablero = useTablero(sprint?.estado === 'Activo' ? sprint.id : '')

  if (sprints.isLoading) return <Cargando />
  if (sprints.isError) {
    return (
      <div className="rounded-lg border border-peligro bg-red-50 p-6 text-center text-peligro" role="alert">
        Error al cargar los reportes. Intenta de nuevo.
      </div>
    )
  }

  if (!sprint) {
    return (
      <div className="rounded-tarjeta border-2 border-dashed border-slate-300 bg-white p-10 text-center">
        <p className="font-medium text-slate-700">Todavía no hay datos para reportar</p>
        <p className="mt-1 text-sm text-slate-500">Los reportes aparecen cuando se inicia el primer sprint.</p>
      </div>
    )
  }

  const avance = sprint.puntosComprometidos > 0 ? Math.round((sprint.puntosCompletados / sprint.puntosComprometidos) * 100) : 0
  const cerrados = (velocidad.data ?? []).filter((v) => sprints.data?.find((s) => s.id === v.sprintId)?.estado === 'Cerrado')
  const velocidadPromedio =
    cerrados.length > 0 ? Math.round(cerrados.reduce((s, v) => s + v.completados, 0) / cerrados.length) : null

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h2 className="text-xl font-bold text-slate-900">Reportes</h2>
        <label className="flex items-center gap-2 text-sm text-slate-600">
          Sprint
          <select
            value={sprint.id}
            onChange={(e) => setSprintElegido(e.target.value)}
            className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
          >
            {conDatos.map((s) => (
              <option key={s.id} value={s.id}>
                {s.nombre}
                {s.estado === 'Activo' ? ' (activo)' : ''}
              </option>
            ))}
          </select>
        </label>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <Indicador titulo="Comprometidos" valor={`${sprint.puntosComprometidos} pts`} detalle={sprint.nombre} />
        <Indicador titulo="Completados" valor={`${sprint.puntosCompletados} pts`} />
        <Indicador titulo="Avance" valor={`${avance} %`} />
        <Indicador
          titulo="Velocidad promedio"
          valor={velocidadPromedio === null ? '—' : `${velocidadPromedio} pts`}
          detalle={cerrados.length > 0 ? pluralizar(cerrados.length, 'sprint cerrado', 'sprints cerrados') : 'Sin sprints cerrados'}
        />
      </div>

      <div className="grid gap-6 xl:grid-cols-2">
        <Panel titulo="Burndown">
          {burndown.isLoading && <Cargando />}
          {burndown.isError && <ErrorCarga texto="No se pudo cargar el burndown." />}
          {burndown.data && <GraficoBurndown datos={burndown.data} />}
        </Panel>

        <Panel titulo="Velocidad">
          {velocidad.isLoading && <Cargando />}
          {velocidad.isError && <ErrorCarga texto="No se pudo cargar la velocidad." />}
          {velocidad.data && <GraficoVelocidad datos={velocidad.data} />}
        </Panel>
      </div>

      {sprint.estado === 'Activo' && (
        <Panel titulo="Historias por estado">
          {tablero.isLoading && <Cargando />}
          {tablero.isError && <ErrorCarga texto="No se pudo cargar el estado de las historias." />}
          {tablero.data && (
            <ul className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
              {COLUMNAS_KANBAN.map((col) => {
                const columna = tablero.data.columnas.find((c) => c.estado === col.estado)
                return (
                  <li key={col.estado} className="rounded-lg bg-slate-50 p-3" style={{ borderLeft: `4px solid ${col.color}` }}>
                    <p className="text-sm text-slate-600">{col.titulo}</p>
                    <p className="text-lg font-bold text-slate-900">
                      {columna?.historias.length ?? 0}{' '}
                      <span className="text-sm font-normal text-slate-500">
                        {(columna?.historias.length ?? 0) === 1 ? 'historia' : 'historias'}
                      </span>
                    </p>
                    <p className="text-xs text-slate-500">{columna?.puntos ?? 0} pts</p>
                  </li>
                )
              })}
            </ul>
          )}
        </Panel>
      )}

      <ResumenSprintIa key={sprint.id} sprintId={sprint.id} />
    </div>
  )
}
