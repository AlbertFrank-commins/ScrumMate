import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import GuardRol from '../components/auth/GuardRol'
import ResumenSprintIa from '../components/ia/ResumenSprintIa'
import TableroKanban from '../components/kanban/TableroKanban'
import Button from '../components/ui/Button'
import Modal from '../components/ui/Modal'
import Spinner from '../components/ui/Spinner'
import { useProyecto } from '../hooks/useProyectos'
import { useCerrarSprint, useSprints } from '../hooks/useSprints'
import { useMoverHistoria, useTablero } from '../hooks/useTablero'
import { formatearFechaCorta } from '../lib/formato'
import { puede } from '../lib/permisos'
import { useProyectoStore } from '../store/proyectoStore'
import { useToastStore } from '../store/toastStore'

function Cargando() {
  return (
    <div className="flex h-64 items-center justify-center">
      <Spinner />
    </div>
  )
}

function ErrorCarga({ mensaje }: { mensaje: string }) {
  return (
    <div className="rounded-lg border border-peligro bg-red-50 p-6 text-center text-peligro" role="alert">
      {mensaje}
    </div>
  )
}

/**
 * Ruta: /proyectos/:id/tablero · Miembro
 * Kanban del sprint activo con 4 columnas, Resumen IA y Cerrar sprint.
 * Responsable: Eliana (Módulo B).
 */
export default function TableroPage() {
  const { id = '' } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const rolActual = useProyectoStore((s) => s.rolActual)
  const mostrarToast = useToastStore((s) => s.mostrarToast)
  const [confirmarCierre, setConfirmarCierre] = useState(false)

  const sprints = useSprints(id)
  const { data: proyecto } = useProyecto(id)
  const activo = sprints.data?.find((s) => s.estado === 'Activo')
  const tablero = useTablero(activo?.id ?? '')
  const mover = useMoverHistoria(id, activo?.id ?? '')
  const cerrar = useCerrarSprint(id)

  if (sprints.isLoading) return <Cargando />
  if (sprints.isError) return <ErrorCarga mensaje="Error al cargar los sprints. Intenta de nuevo." />

  if (!activo) {
    return (
      <div className="rounded-tarjeta border-2 border-dashed border-slate-300 bg-white p-10 text-center">
        <p className="font-medium text-slate-700">No hay un sprint activo</p>
        <p className="mt-1 text-sm text-slate-500">El Scrum Master inicia un sprint desde la pantalla de Sprints.</p>
        <Link to={`/proyectos/${id}/sprints`} className="mt-4 inline-block text-sm font-semibold text-primario hover:underline">
          Ir a Sprints
        </Link>
      </div>
    )
  }

  const miembrosNombres = Object.fromEntries((proyecto?.miembros ?? []).map((m) => [m.usuarioId, m.nombre]))

  async function handleCerrar() {
    if (!activo) return
    try {
      await cerrar.mutateAsync(activo.id)
      setConfirmarCierre(false)
      mostrarToast('Sprint cerrado', 'exito')
    } catch {
      // RN-06: el interceptor ya mostró el motivo.
      setConfirmarCierre(false)
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-xl font-bold text-slate-900">Tablero · {activo.nombre}</h2>
          <p className="text-sm text-slate-500">
            {formatearFechaCorta(activo.fechaInicio)} – {formatearFechaCorta(activo.fechaFin)}
            {activo.meta ? ` · ${activo.meta}` : ''}
          </p>
          <p className="mt-1 text-sm text-slate-600">
            {activo.puntosCompletados} de {activo.puntosComprometidos} puntos completados
          </p>
        </div>
        <GuardRol accion="gestionarSprint">
          <Button variante="secundario" onClick={() => setConfirmarCierre(true)}>
            Cerrar sprint
          </Button>
        </GuardRol>
      </div>

      {tablero.isLoading && <Cargando />}
      {tablero.isError && <ErrorCarga mensaje="Error al cargar el tablero. Intenta de nuevo." />}
      {tablero.data && (
        <TableroKanban
          tablero={tablero.data}
          miembrosNombres={miembrosNombres}
          puedeMover={puede(rolActual, 'moverTarjeta')}
          onMover={(historiaId, estado) => mover.mutate({ historiaId, estado })}
          onAbrirHistoria={(historiaId) => navigate(`/proyectos/${id}/historias/${historiaId}`)}
        />
      )}

      <ResumenSprintIa sprintId={activo.id} />

      <Modal abierto={confirmarCierre} titulo={`Cerrar ${activo.nombre}`} onCerrar={() => setConfirmarCierre(false)}>
        <p className="text-sm text-slate-600">
          Las historias en “Por hacer” y “En progreso” volverán al backlog. No se puede cerrar si hay historias en
          “En revisión”.
        </p>
        <div className="mt-6 flex justify-end gap-2">
          <Button variante="secundario" onClick={() => setConfirmarCierre(false)}>
            Cancelar
          </Button>
          <Button variante="peligro" cargando={cerrar.isPending} onClick={() => void handleCerrar()}>
            Cerrar sprint
          </Button>
        </div>
      </Modal>
    </div>
  )
}
