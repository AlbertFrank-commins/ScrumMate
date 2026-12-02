import { PUNTOS_FIBONACCI } from '../../lib/constantes'

interface SelectorPuntosProps {
  valor?: number | null
  onCambiar: (puntos: number) => void
}

/**
 * Botones Fibonacci 1,2,3,5,8,13,21 (RN-04).
 * El valor actualmente seleccionado se resalta con el color primario.
 */
export default function SelectorPuntos({ valor, onCambiar }: SelectorPuntosProps) {
  return (
    <div className="flex flex-wrap gap-2" role="group" aria-label="Puntos de historia">
      {PUNTOS_FIBONACCI.map((p) => {
        const activo = p === valor
        return (
          <button
            key={p}
            type="button"
            onClick={() => onCambiar(p)}
            aria-pressed={activo}
            className={
              `w-10 h-10 rounded-lg text-sm font-semibold transition-colors focus:outline-none focus:ring-2 focus:ring-primario focus:ring-offset-1 ` +
              (activo
                ? 'bg-primario text-white shadow'
                : 'bg-primario-suave text-primario hover:bg-indigo-200')
            }
          >
            {p}
          </button>
        )
      })}
    </div>
  )
}
