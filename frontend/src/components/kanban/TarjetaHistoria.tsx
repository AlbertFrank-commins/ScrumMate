import type { Historia, Prioridad } from '../../api/tipos'
import { ETIQUETA_PRIORIDAD } from '../../lib/constantes'
import { iniciales } from '../../lib/formato'
import Badge from '../ui/Badge'

const COLOR_PRIORIDAD: Record<Prioridad, 'peligro' | 'advertencia' | 'exito' | 'gris'> = {
  Critica: 'peligro',
  Alta: 'advertencia',
  Media: 'exito',
  Baja: 'gris',
}

interface TarjetaHistoriaProps {
  historia: Historia
  nombreAsignado?: string
  onClick?: () => void
}

/**
 * Tarjeta de historia (igual al componente TarjetaHistoria de Figma):
 * código, título, prioridad, puntos e iniciales del asignado.
 * Responsable: Eliana (Módulo B).
 */
export default function TarjetaHistoria({ historia, nombreAsignado, onClick }: TarjetaHistoriaProps) {
  const codigo = `#${historia.id.slice(-4).toUpperCase()}`

  return (
    <div
      role={onClick ? 'button' : undefined}
      tabIndex={onClick ? 0 : undefined}
      onClick={onClick}
      onKeyDown={(e) => {
        if (onClick && e.key === 'Enter') onClick()
      }}
      aria-label={onClick ? `Ver detalle de historia: ${historia.titulo}` : undefined}
      className="rounded-lg border border-slate-200 bg-white p-3 shadow-sm transition-shadow hover:shadow-md"
    >
      <p className="font-mono text-xs text-slate-400">{codigo}</p>
      <p className="mt-1 text-sm font-medium text-slate-800">{historia.titulo}</p>
      <div className="mt-3 flex items-center gap-2">
        <Badge texto={ETIQUETA_PRIORIDAD[historia.prioridad]} color={COLOR_PRIORIDAD[historia.prioridad]} />
        <span className="flex-1" />
        {historia.puntos !== undefined && (
          <span
            className="flex h-6 w-6 items-center justify-center rounded-full bg-primario-suave text-xs font-bold text-primario"
            aria-label={`${historia.puntos} puntos`}
          >
            {historia.puntos}
          </span>
        )}
        {nombreAsignado ? (
          <span
            className="flex h-6 w-6 items-center justify-center rounded-full bg-lateral text-[10px] font-bold text-white"
            title={nombreAsignado}
            aria-label={`Asignado a ${nombreAsignado}`}
          >
            {iniciales(nombreAsignado)}
          </span>
        ) : (
          <span className="h-6 w-6 rounded-full border-2 border-dashed border-slate-300" aria-label="Sin asignar" />
        )}
      </div>
    </div>
  )
}
