import { Link, NavLink, useNavigate, useParams } from 'react-router-dom'
import type { RolProyecto } from '../../api/tipos'
import { iniciales } from '../../lib/formato'
import { useProyectoStore } from '../../store/proyectoStore'
import { useSesionStore } from '../../store/sesionStore'
import GuardRol from '../auth/GuardRol'
import Badge from '../ui/Badge'

interface BarraLateralProps {
  proyectoNombre?: string
  rolActual?: RolProyecto | null
}

const ETIQUETAS_ROL: Record<RolProyecto, string> = {
  ProductOwner: 'Product Owner',
  ScrumMaster: 'Scrum Master',
  Desarrollador: 'Desarrollador',
}

const ENLACES_MIEMBRO = [
  { ruta: 'backlog', etiqueta: 'Backlog' },
  { ruta: 'sprints', etiqueta: 'Sprints' },
  { ruta: 'tablero', etiqueta: 'Tablero' },
  { ruta: 'reportes', etiqueta: 'Reportes' },
  { ruta: 'asistente', etiqueta: 'Asistente IA' },
] as const

function claseEnlace({ isActive }: { isActive: boolean }) {
  return `block rounded-lg px-3 py-2 text-sm font-medium transition-colors ${
    isActive ? 'bg-primario text-white' : 'text-indigo-100 hover:bg-white/10 hover:text-white'
  }`
}

/**
 * Navegación del proyecto: Backlog, Sprints, Tablero, Reportes, Asistente IA, Configuración.
 * Responsable: Eliana (Módulo B).
 */
export default function BarraLateral({ proyectoNombre, rolActual }: BarraLateralProps) {
  const { id = '' } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const usuario = useSesionStore((state) => state.usuario)
  const cerrarSesion = useSesionStore((state) => state.cerrarSesion)
  const rolEnStore = useProyectoStore((state) => state.rolActual)
  const limpiarProyecto = useProyectoStore((state) => state.limpiarProyecto)

  const rolVisible = rolActual ?? rolEnStore

  function manejarCerrarSesion() {
    cerrarSesion()
    limpiarProyecto()
    navigate('/login', { replace: true })
  }

  return (
    <div className="flex h-full flex-col justify-between gap-6">
      <div>
        <Link
          to="/proyectos"
          className="inline-flex items-center gap-1 text-xs font-medium text-indigo-200 hover:text-white"
        >
          ← Mis proyectos
        </Link>

        <div className="mt-4 border-b border-white/15 pb-4">
          <h2 className="truncate text-base font-bold text-white">
            {proyectoNombre ?? 'Proyecto'}
          </h2>
          {rolVisible && (
            <div className="mt-2">
              <Badge texto={ETIQUETAS_ROL[rolVisible]} color="primario" />
            </div>
          )}
        </div>

        <nav aria-label="Navegación del proyecto" className="mt-4 flex flex-col gap-1">
          {ENLACES_MIEMBRO.map((enlace) => (
            <NavLink
              key={enlace.ruta}
              to={`/proyectos/${id}/${enlace.ruta}`}
              className={claseEnlace}
            >
              {enlace.etiqueta}
            </NavLink>
          ))}

          <GuardRol accion="gestionarMiembros">
            <NavLink to={`/proyectos/${id}/configuracion`} className={claseEnlace}>
              Configuración
            </NavLink>
          </GuardRol>
        </nav>
      </div>

      <div className="border-t border-white/15 pt-4">
        {usuario && (
          <div className="mb-3 flex items-center gap-3">
            <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-primario text-xs font-semibold text-white">
              {iniciales(usuario.nombre)}
            </span>
            <div className="min-w-0">
              <p className="truncate text-sm font-medium text-white">{usuario.nombre}</p>
              <p className="truncate text-xs text-indigo-200">{usuario.email}</p>
            </div>
          </div>
        )}
        <button
          type="button"
          onClick={manejarCerrarSesion}
          className="w-full rounded-lg border border-white/20 px-3 py-2 text-left text-xs font-medium text-indigo-100 transition-colors hover:bg-white/10 hover:text-white focus:outline-none focus:ring-2 focus:ring-white/50"
        >
          Cerrar sesión
        </button>
      </div>
    </div>
  )
}
