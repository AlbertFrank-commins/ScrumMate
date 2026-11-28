import { forwardRef, useId, type InputHTMLAttributes } from 'react'

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string
  error?: string
}

/**
 * Campo de texto con etiqueta y mensaje de error.
 * Responsable: Eliana (Módulo B).
 */
const Input = forwardRef<HTMLInputElement, InputProps>(function Input(
  { label, error, id, className = '', ...props },
  ref,
) {
  const generatedId = useId()
  const inputId = id ?? generatedId
  const errorId = `${inputId}-error`

  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={inputId} className="text-sm font-medium text-slate-700">
        {label}
      </label>
      <input
        ref={ref}
        id={inputId}
        aria-invalid={error ? true : undefined}
        aria-describedby={error ? errorId : undefined}
        className={`rounded-lg border px-3 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:outline-none focus:ring-2 ${
          error
            ? 'border-peligro focus:border-peligro focus:ring-peligro/30'
            : 'border-slate-300 focus:border-primario focus:ring-primario/30'
        } disabled:cursor-not-allowed disabled:bg-slate-100 ${className}`.trim()}
        {...props}
      />
      {error && (
        <p id={errorId} role="alert" className="text-xs text-peligro">
          {error}
        </p>
      )}
    </div>
  )
})

export default Input
