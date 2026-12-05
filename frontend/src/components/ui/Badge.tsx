type BadgeColor = 'gris' | 'primario' | 'exito' | 'advertencia' | 'peligro' | 'ia'

interface BadgeProps {
  texto: string
  color?: BadgeColor
  className?: string
}

const CLASES_COLOR: Record<BadgeColor, string> = {
  gris: 'bg-slate-100 text-slate-700',
  primario: 'bg-primario-suave text-primario-oscuro',
  exito: 'bg-green-100 text-green-800',
  advertencia: 'bg-amber-100 text-amber-800',
  peligro: 'bg-red-100 text-red-800',
  ia: 'bg-purple-100 text-purple-800',
}

/**
 * Etiqueta redondeada para prioridad, puntos, épica o rol.
 * Responsable: Eliana (Módulo B).
 */
export default function Badge({ texto, color = 'gris', className = '' }: BadgeProps) {
  return (
    <span
      className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ${CLASES_COLOR[color]} ${className}`.trim()}
    >
      {texto}
    </span>
  )
}
