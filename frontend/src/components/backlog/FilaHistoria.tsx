import { useNavigate, useParams } from 'react-router-dom'
import type { Epica, Historia } from '../../api/tipos'
import Badge from '../ui/Badge'
import { iniciales } from '../../lib/formato'

interface FilaHistoriaProps {
  historia: Historia
  epicas?: Epica[]
  miembrosNombres?: Record<string, string>
}

const colorPrioridad: Record<string, 'peligro' | 'advertencia' | 'exito' | 'gris'> = {
  Critica: 'peligro',
  Alta: 'advertencia',
  Media: 'exito',
  Baja: 'gris',
}

export default function FilaHistoria({ historia, epicas = [], miembrosNombres = {} }: FilaHistoriaProps) {
  const { id: proyectoId } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const epica = epicas.find((e) => e.id === historia.epicaId)
  const codigo = `#${historia.id.slice(-4).toUpperCase()}`
  const nombreAsignado = historia.asignadoAId ? miembrosNombres[historia.asignadoAId] : undefined

  return (
    <li
      className="flex items-center gap-3 rounded-lg border border-gray-100 bg-white px-4 py-3 shadow-sm hover:shadow-md cursor-pointer transition-shadow"
      onClick={() => navigate(`/proyectos/${proyectoId}/historias/${historia.id}`)}
      role="button"
      tabIndex={0}
      onKeyDown={(e) => { if (e.key === 'Enter') navigate(`/proyectos/${proyectoId}/historias/${historia.id}`) }}
      aria-label={`Ver detalle de historia: ${historia.titulo}`}
    >
      {/* Código */}
      <span className="shrink-0 font-mono text-xs text-gray-400 w-12">{codigo}</span>

      {/* Título */}
      <span className="min-w-[6rem] flex-1 truncate text-sm font-medium text-gray-800" title={historia.titulo}>
        {historia.titulo}
      </span>

      {/* Épica */}
      {epica && (
        <span
          className="hidden max-w-[10rem] truncate rounded-full px-2 py-0.5 text-xs font-medium text-white sm:inline-block"
          style={{ backgroundColor: epica.color }}
          title={epica.titulo}
        >
          {epica.titulo}
        </span>
      )}

      {/* Prioridad */}
      <Badge texto={historia.prioridad} color={colorPrioridad[historia.prioridad] ?? 'gris'} />

      {/* Puntos */}
      {historia.puntos != null && (
        <span className="shrink-0 w-7 h-7 rounded-full bg-primario-suave text-primario text-xs font-bold flex items-center justify-center">
          {historia.puntos}
        </span>
      )}

      {/* Avatar asignado */}
      {nombreAsignado ? (
        <span
          className="shrink-0 w-7 h-7 rounded-full bg-lateral text-white text-xs font-bold flex items-center justify-center uppercase"
          title={nombreAsignado}
          aria-label={`Asignado a ${nombreAsignado}`}
        >
          {iniciales(nombreAsignado)}
        </span>
      ) : (
        <span className="shrink-0 w-7 h-7 rounded-full border-2 border-dashed border-gray-300" aria-label="Sin asignar" />
      )}
    </li>
  )
}
