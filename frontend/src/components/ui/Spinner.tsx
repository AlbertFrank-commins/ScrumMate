interface SpinnerProps {
  tamano?: number
  etiqueta?: string
  className?: string
}

/**
 * Indicador de carga.
 * Responsable: Eliana (Módulo B).
 */
export default function Spinner({
  tamano = 20,
  etiqueta = 'Cargando...',
  className = 'text-primario',
}: SpinnerProps) {
  return (
    <span
      role="status"
      aria-label={etiqueta}
      className={`inline-flex items-center justify-center ${className}`}
    >
      <svg
        width={tamano}
        height={tamano}
        viewBox="0 0 24 24"
        fill="none"
        aria-hidden="true"
        className="animate-spin"
      >
        <circle
          className="opacity-25"
          cx="12"
          cy="12"
          r="10"
          stroke="currentColor"
          strokeWidth="4"
        />
        <path
          className="opacity-75"
          fill="currentColor"
          d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"
        />
      </svg>
      <span className="sr-only">{etiqueta}</span>
    </span>
  )
}
