interface ToastProps {
  mensaje: string
  tipo?: 'exito' | 'error'
  onCerrar?: () => void
}

const CLASES_TIPO = {
  exito: 'border-exito bg-green-50 text-green-900',
  error: 'border-peligro bg-red-50 text-red-900',
} as const

/**
 * Notificación temporal.
 * Responsable: Eliana (Módulo B).
 */
export default function Toast({ mensaje, tipo = 'exito', onCerrar }: ToastProps) {
  return (
    <div
      role={tipo === 'error' ? 'alert' : 'status'}
      className={`flex items-center justify-between gap-3 rounded-lg border-l-4 px-4 py-3 text-sm font-medium shadow-md ${CLASES_TIPO[tipo]}`}
    >
      <span>{mensaje}</span>
      {onCerrar && (
        <button
          type="button"
          onClick={onCerrar}
          aria-label="Cerrar notificación"
          className="rounded p-1 opacity-70 transition-opacity hover:opacity-100 focus:outline-none focus:ring-2 focus:ring-current"
        >
          <svg width="16" height="16" viewBox="0 0 20 20" fill="none" aria-hidden="true">
            <path
              d="M5 5l10 10M15 5L5 15"
              stroke="currentColor"
              strokeWidth="1.75"
              strokeLinecap="round"
            />
          </svg>
        </button>
      )}
    </div>
  )
}
