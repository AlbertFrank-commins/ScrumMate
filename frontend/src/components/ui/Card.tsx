import type { ReactNode } from 'react'

interface CardProps {
  children?: ReactNode
  titulo?: string
  className?: string
}

/**
 * Contenedor blanco con borde y sombra suave.
 * Responsable: Eliana (Módulo B).
 */
export default function Card({ children, titulo, className = '' }: CardProps) {
  return (
    <div
      className={`rounded-tarjeta border border-slate-200 bg-white p-6 shadow-sm ${className}`.trim()}
    >
      {titulo && <h3 className="mb-3 text-base font-semibold text-slate-900">{titulo}</h3>}
      {children}
    </div>
  )
}
