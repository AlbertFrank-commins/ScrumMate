import { useState } from 'react'
import type { Criterio } from '../../api/tipos'

interface EditorCriteriosProps {
  criterios: Criterio[]
  onAgregar: (dado: string, cuando: string, entonces: string) => void
  onMarcar: (id: string, cumplido: boolean) => void
  /** RN-02: solo el PO agrega criterios; los demás solo ven y marcan. */
  puedeAgregar?: boolean
}

/**
 * Lista de criterios Dado/Cuando/Entonces con checkbox para marcar cumplido,
 * y formulario para agregar nuevos criterios.
 */
export default function EditorCriterios({
  criterios,
  onAgregar,
  onMarcar,
  puedeAgregar = true,
}: EditorCriteriosProps) {
  const [dado, setDado] = useState('')
  const [cuando, setCuando] = useState('')
  const [entonces, setEntonces] = useState('')
  const [error, setError] = useState('')

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    if (!dado.trim() || !cuando.trim() || !entonces.trim()) {
      setError('Los tres campos son obligatorios.')
      return
    }
    setError('')
    onAgregar(dado.trim(), cuando.trim(), entonces.trim())
    setDado('')
    setCuando('')
    setEntonces('')
  }

  return (
    <div className="space-y-4">
      <h3 className="font-semibold text-gray-700">Criterios de aceptación</h3>

      {criterios.length === 0 && <p className="text-sm text-gray-400 italic">Sin criterios aún.</p>}

      <ul className="space-y-3">
        {criterios.map((c) => (
          <li
            key={c.id}
            className="flex items-start gap-3 rounded-lg border border-gray-100 bg-gray-50 p-3"
          >
            <input
              type="checkbox"
              id={`criterio-${c.id}`}
              checked={c.cumplido}
              onChange={(e) => onMarcar(c.id, e.target.checked)}
              className="mt-0.5 h-4 w-4 cursor-pointer accent-primario"
              aria-label={`Marcar criterio cumplido: Dado ${c.dado}`}
            />
            <label htmlFor={`criterio-${c.id}`} className="cursor-pointer space-y-0.5 text-sm">
              <span className={c.cumplido ? 'line-through text-gray-400' : 'text-gray-700'}>
                <span className="font-medium text-primario">Dado</span> {c.dado},{' '}
                <span className="font-medium text-primario">cuando</span> {c.cuando},{' '}
                <span className="font-medium text-primario">entonces</span> {c.entonces}
              </span>
            </label>
          </li>
        ))}
      </ul>

      {puedeAgregar && (
        <form
          onSubmit={handleSubmit}
          className="rounded-lg border border-dashed border-gray-200 p-4 space-y-3"
        >
          <p className="text-xs font-semibold uppercase tracking-wide text-gray-400">
            Agregar criterio
          </p>
          {error && (
            <p role="alert" className="text-xs text-peligro">
              {error}
            </p>
          )}
          {[
            { label: 'Dado', value: dado, setter: setDado, id: 'dado' },
            { label: 'Cuando', value: cuando, setter: setCuando, id: 'cuando' },
            { label: 'Entonces', value: entonces, setter: setEntonces, id: 'entonces' },
          ].map(({ label, value, setter, id }) => (
            <div key={id}>
              <label htmlFor={id} className="mb-1 block text-xs font-medium text-gray-600">
                {label}
              </label>
              <input
                id={id}
                type="text"
                value={value}
                onChange={(e) => setter(e.target.value)}
                placeholder={`${label}...`}
                className="w-full rounded-lg border border-gray-300 px-3 py-1.5 text-sm focus:border-primario focus:outline-none focus:ring-1 focus:ring-primario"
              />
            </div>
          ))}
          <button
            type="submit"
            className="rounded-lg bg-primario-suave px-4 py-1.5 text-sm font-medium text-primario hover:bg-indigo-200 transition-colors"
          >
            + Agregar
          </button>
        </form>
      )}
    </div>
  )
}
