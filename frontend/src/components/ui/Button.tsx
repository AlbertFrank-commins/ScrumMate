import type { ButtonHTMLAttributes } from 'react'
import Spinner from './Spinner'

type VarianteButton = 'primario' | 'secundario' | 'peligro' | 'texto'

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variante?: VarianteButton
  cargando?: boolean
}

const CLASES_VARIANTE: Record<VarianteButton, string> = {
  primario: 'bg-primario text-white hover:bg-primario-oscuro',
  secundario: 'border border-slate-300 bg-white text-slate-700 hover:bg-slate-50',
  peligro: 'bg-peligro text-white hover:bg-red-700',
  texto: 'bg-transparent text-primario hover:bg-primario-suave',
}

/**
 * Botón con variantes de estilo y estado de carga.
 * Responsable: Eliana (Módulo B).
 */
export default function Button({
  variante = 'primario',
  cargando = false,
  disabled,
  className = '',
  type = 'button',
  children,
  ...props
}: ButtonProps) {
  return (
    <button
      type={type}
      disabled={Boolean(disabled) || cargando}
      aria-busy={cargando || undefined}
      className={`inline-flex items-center justify-center gap-2 rounded-lg px-4 py-2 text-sm font-semibold transition-colors focus:outline-none focus:ring-2 focus:ring-primario focus:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50 ${CLASES_VARIANTE[variante]} ${className}`.trim()}
      {...props}
    >
      {cargando && <Spinner tamano={16} className="text-current" />}
      {children}
    </button>
  )
}
