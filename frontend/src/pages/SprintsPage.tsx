import { useState } from 'react'
import { useParams } from 'react-router-dom'
import type { CrearSprintDto, EstadoSprint, Sprint } from '../api/tipos'
import GuardRol from '../components/auth/GuardRol'
import FormSprint from '../components/sprints/FormSprint'
import TarjetaSprint from '../components/sprints/TarjetaSprint'
import Button from '../components/ui/Button'
import Modal from '../components/ui/Modal'
import Spinner from '../components/ui/Spinner'
import { useCrearSprint, useIniciarSprint, useSprints } from '../hooks/useSprints'
import { useToastStore } from '../store/toastStore'

const SECCIONES: { estado: EstadoSprint; titulo: string }[] = [
  { estado: 'Activo', titulo: 'Sprint activo' },
  { estado: 'Planificado', titulo: 'Planificados' },
  { estado: 'Cerrado', titulo: 'Cerrados' },
]

/**
 * Ruta: /proyectos/:id/sprints · Miembro
 * Sprints planificados, activo y cerrados; crear e iniciar sprint (SM).
 * Responsable: Eliana (Módulo B).
 */
export default function SprintsPage() {
  const { id = '' } = useParams<{ id: string }>()
  const { data: sprints, isLoading, isError, refetch } = useSprints(id)
  const crearSprint = useCrearSprint(id)
  const iniciarSprint = useIniciarSprint(id)
  const mostrarToast = useToastStore((s) => s.mostrarToast)
  const [modalAbierto, setModalAbierto] = useState(false)

  async function handleCrear(dto: CrearSprintDto) {
    try {
      await crearSprint.mutateAsync(dto)
      setModalAbierto(false)
      mostrarToast('Sprint creado', 'exito')
    } catch {
      // El interceptor ya mostró el error (p. ej. RN-08).
    }
  }

  async function handleIniciar(sprintId: string) {
    try {
      await iniciarSprint.mutateAsync(sprintId)
      mostrarToast('Sprint iniciado', 'exito')
    } catch {
      // RN-01 / RN-03: el interceptor ya mostró el error.
    }
  }

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Spinner />
      </div>
    )
  }

  if (isError) {
    return (
      <div className="rounded-lg border border-peligro bg-red-50 p-6 text-center text-peligro" role="alert">
        <p>Error al cargar los sprints.</p>
        <Button variante="secundario" className="mt-3" onClick={() => void refetch()}>
          Reintentar
        </Button>
      </div>
    )
  }

  const lista = sprints ?? []
  const porEstado = (estado: EstadoSprint): Sprint[] => lista.filter((s) => s.estado === estado)

  return (
    <div className="space-y-8">
      <div className="flex items-center justify-between">
        <h2 className="text-xl font-bold text-slate-900">Sprints</h2>
        <GuardRol accion="gestionarSprint">
          <Button onClick={() => setModalAbierto(true)}>+ Nuevo sprint</Button>
        </GuardRol>
      </div>

      {lista.length === 0 ? (
        <div className="rounded-tarjeta border-2 border-dashed border-slate-300 bg-white p-10 text-center text-slate-500">
          <p className="font-medium text-slate-700">Todavía no hay sprints</p>
          <p className="mt-1 text-sm">El Scrum Master puede crear el primero con “Nuevo sprint”.</p>
        </div>
      ) : (
        SECCIONES.map(({ estado, titulo }) => {
          const deEstado = porEstado(estado)
          if (deEstado.length === 0) return null
          return (
            <section key={estado} aria-labelledby={`seccion-${estado}`}>
              <h3 id={`seccion-${estado}`} className="mb-3 text-sm font-semibold uppercase tracking-wide text-slate-500">
                {titulo}
              </h3>
              <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
                {deEstado.map((sprint) => (
                  <TarjetaSprint
                    key={sprint.id}
                    sprint={sprint}
                    proyectoId={id}
                    onIniciar={handleIniciar}
                    iniciando={iniciarSprint.isPending && iniciarSprint.variables === sprint.id}
                  />
                ))}
              </div>
            </section>
          )
        })
      )}

      <Modal abierto={modalAbierto} titulo="Nuevo sprint" onCerrar={() => setModalAbierto(false)}>
        <FormSprint onGuardar={handleCrear} cargando={crearSprint.isPending} />
      </Modal>
    </div>
  )
}
