import { useState } from 'react'
import { useParams } from 'react-router-dom'
import { useBacklog, useCrearHistoria, useEpicas, useReordenarBacklog } from '../hooks/useBacklog'
import { useProyecto } from '../hooks/useProyectos'
import ListaBacklog from '../components/backlog/ListaBacklog'
import FormHistoria from '../components/backlog/FormHistoria'
import Modal from '../components/ui/Modal'
import Button from '../components/ui/Button'
import GuardRol from '../components/auth/GuardRol'
import Spinner from '../components/ui/Spinner'
import type { CrearHistoriaDto } from '../api/tipos'
import PanelIaHistorias from '../components/ia/PanelIaHistorias'

export default function BacklogPage() {
  const { id = '' } = useParams<{ id: string }>()
  const { data: historias, isLoading, isError } = useBacklog(id)
  const { data: epicas } = useEpicas(id)
  const { data: proyecto } = useProyecto(id)
  const crearHistoria = useCrearHistoria(id)
  const reordenar = useReordenarBacklog(id)
  const [modalAbierto, setModalAbierto] = useState(false)
  const [epicaFiltro, setEpicaFiltro] = useState<string | null>(null)

  const miembrosNombres: Record<string, string> =
    proyecto?.miembros.reduce<Record<string, string>>((acc, m) => {
      acc[m.usuarioId] = m.nombre
      return acc
    }, {}) ?? {}

  const historiasFiltradas = epicaFiltro
    ? (historias ?? []).filter((h) => h.epicaId === epicaFiltro)
    : (historias ?? [])

  async function handleGuardar(dto: CrearHistoriaDto) {
    await crearHistoria.mutateAsync(dto)
    setModalAbierto(false)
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
        Error al cargar el backlog. Intenta de nuevo.
      </div>
    )
  }

  return (
    <div className="flex h-full flex-col gap-6 xl:flex-row">
      {/* Bajo 1280 px el panel IA pasa debajo de la lista para no dejar sin espacio los títulos. */}
      {/* Columna izquierda: Backlog */}
      <div className="flex-1 min-w-0 space-y-4">
        <div className="flex items-center justify-between">
          <h2 className="text-xl font-bold text-gray-900">Backlog</h2>
          <GuardRol accion="crearHistoria">
            <Button variante="primario" onClick={() => setModalAbierto(true)}>
              + Nueva historia
            </Button>
          </GuardRol>
        </div>

        {/* Filtros de épica */}
        {(epicas ?? []).length > 0 && (
          <div className="flex flex-wrap gap-2">
            <button
              onClick={() => setEpicaFiltro(null)}
              className={`rounded-full px-3 py-1 text-xs font-medium transition-colors ${
                epicaFiltro === null
                  ? 'bg-primario text-white'
                  : 'bg-gray-100 text-gray-600 hover:bg-gray-200'
              }`}
            >
              Todas
            </button>
            {(epicas ?? []).map((e) => (
              <button
                key={e.id}
                onClick={() => setEpicaFiltro(e.id === epicaFiltro ? null : e.id)}
                className={`rounded-full px-3 py-1 text-xs font-medium transition-colors`}
                style={
                  epicaFiltro === e.id
                    ? { backgroundColor: e.color, color: 'white' }
                    : { backgroundColor: '#f3f4f6', color: '#374151' }
                }
              >
                {e.titulo}
              </button>
            ))}
          </div>
        )}

        <ListaBacklog
          historias={historiasFiltradas}
          epicas={epicas}
          miembrosNombres={miembrosNombres}
          onReordenar={(ids) => reordenar.mutate(ids)}
        />
      </div>

      {/* Columna derecha: Panel IA (solo PO, RN-02) */}
      <GuardRol accion="generarHistoriasIa">
        <aside className="w-full xl:w-80 xl:shrink-0">
          <PanelIaHistorias proyectoId={id} />
        </aside>
      </GuardRol>

      {/* Modal crear historia */}
      <Modal
        abierto={modalAbierto}
        onCerrar={() => setModalAbierto(false)}
        titulo="Nueva historia de usuario"
      >
        <FormHistoria
          epicas={epicas}
          onGuardar={handleGuardar}
          cargando={crearHistoria.isPending}
        />
      </Modal>
    </div>
  )
}
