import { useParams } from 'react-router-dom'
import { useHistoria, useEstimar, useAgregarCriterio, useMarcarCriterio, useAsignar } from '../hooks/useBacklog'
import { useProyecto } from '../hooks/useProyectos'
import SelectorPuntos from '../components/backlog/SelectorPuntos'
import EditorCriterios from '../components/backlog/EditorCriterios'
import GuardRol from '../components/auth/GuardRol'
import BotonSugerirIa from '../components/ia/BotonSugerirIa'
import Badge from '../components/ui/Badge'
import Spinner from '../components/ui/Spinner'
import type { Prioridad } from '../api/tipos'
import { puede } from '../lib/permisos'
import { useProyectoStore } from '../store/proyectoStore'

const colorPrioridad: Record<Prioridad, 'peligro' | 'advertencia' | 'exito' | 'gris'> = {
  Critica: 'peligro',
  Alta: 'advertencia',
  Media: 'exito',
  Baja: 'gris',
}

const etiquetaEstado: Record<string, string> = {
  PorHacer: 'Por hacer',
  EnProgreso: 'En progreso',
  EnRevision: 'En revisión',
  Hecho: 'Hecho',
}

export default function HistoriaDetallePage() {
  const { historiaId = '', id: proyectoId = '' } = useParams<{ id: string; historiaId: string }>()
  const { data, isLoading, isError } = useHistoria(historiaId)
  const { data: proyecto } = useProyecto(proyectoId)
  const estimar = useEstimar(historiaId)
  const agregarCriterio = useAgregarCriterio(historiaId)
  const marcarCriterio = useMarcarCriterio(historiaId)
  const asignar = useAsignar(historiaId)
  const rolActual = useProyectoStore((s) => s.rolActual)

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Spinner />
      </div>
    )
  }

  if (isError || !data) {
    return (
      <div className="rounded-lg border border-peligro bg-red-50 p-6 text-center text-peligro" role="alert">
        Error al cargar la historia. Intenta de nuevo.
      </div>
    )
  }

  const { historia, criterios } = data
  const miembros = proyecto?.miembros ?? []

  return (
    <div className="mx-auto max-w-3xl space-y-8 py-6">
      {/* Cabecera */}
      <div className="flex items-start gap-3">
        <div className="flex-1">
          <p className="font-mono text-xs text-gray-400 mb-1">#{historia.id.slice(-4).toUpperCase()}</p>
          <h1 className="text-2xl font-bold text-gray-900">{historia.titulo}</h1>
          {historia.descripcion && (
            <p className="mt-2 text-gray-600 text-sm">{historia.descripcion}</p>
          )}
        </div>
        <div className="flex gap-2 items-center">
          <Badge texto={historia.prioridad} color={colorPrioridad[historia.prioridad]} />
          <span className="rounded-full bg-gray-100 px-3 py-1 text-xs font-medium text-gray-600">
            {etiquetaEstado[historia.estado] ?? historia.estado}
          </span>
        </div>
      </div>

      {/* Puntos de historia */}
      <section className="rounded-lg border border-gray-100 bg-white p-5 shadow-sm space-y-3">
        <h2 className="font-semibold text-gray-700">Estimación (puntos)</h2>
        <SelectorPuntos
          valor={historia.puntos}
          onCambiar={(p) => estimar.mutate(p)}
        />
        <GuardRol accion="sugerirEstimacionIa">
          <BotonSugerirIa tipo="estimacion" historiaId={historiaId} />
        </GuardRol>
      </section>

      {/* Responsable */}
      <section className="rounded-lg border border-gray-100 bg-white p-5 shadow-sm space-y-3">
        <h2 className="font-semibold text-gray-700">Responsable</h2>
        <select
          className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-1 focus:ring-primario"
          value={historia.asignadoAId ?? ''}
          onChange={(e) => asignar.mutate(e.target.value || null)}
          aria-label="Asignar responsable"
        >
          <option value="">Sin asignar</option>
          {miembros.map((m) => (
            <option key={m.usuarioId} value={m.usuarioId}>
              {m.nombre} ({m.rol})
            </option>
          ))}
        </select>
      </section>

      {/* Criterios de aceptación */}
      <section className="rounded-lg border border-gray-100 bg-white p-5 shadow-sm">
        <EditorCriterios
          criterios={criterios}
          onAgregar={(dado, cuando, entonces) =>
            agregarCriterio.mutate({ dado, cuando, entonces })
          }
          onMarcar={(id, cumplido) => marcarCriterio.mutate({ criterioId: id, cumplido })}
          puedeAgregar={puede(rolActual, 'agregarCriterio')}
        />
        <GuardRol accion="generarCriteriosIa">
          <div className="mt-4 border-t border-gray-100 pt-3">
            <BotonSugerirIa tipo="criterios" historiaId={historiaId} />
          </div>
        </GuardRol>
      </section>
    </div>
  )
}
