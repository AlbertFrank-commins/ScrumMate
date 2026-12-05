import { render, screen, fireEvent } from '@testing-library/react'
import { describe, it, expect, vi } from 'vitest'
import SelectorPuntos from './SelectorPuntos'
import { PUNTOS_FIBONACCI } from '../../lib/constantes'

describe('SelectorPuntos', () => {
  it('renderiza todos los valores Fibonacci', () => {
    render(<SelectorPuntos onCambiar={vi.fn()} />)
    PUNTOS_FIBONACCI.forEach((p: number) => {
      expect(screen.getByRole('button', { name: String(p) })).toBeInTheDocument()
    })
  })

  it('resalta el valor seleccionado con aria-pressed', () => {
    render(<SelectorPuntos valor={5} onCambiar={vi.fn()} />)
    expect(screen.getByRole('button', { name: '5' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: '3' })).toHaveAttribute('aria-pressed', 'false')
  })

  it('llama onCambiar con el valor seleccionado', () => {
    const onCambiar = vi.fn()
    render(<SelectorPuntos onCambiar={onCambiar} />)
    fireEvent.click(screen.getByRole('button', { name: '8' }))
    expect(onCambiar).toHaveBeenCalledWith(8)
  })

  it('no tiene ningún botón seleccionado cuando valor es undefined', () => {
    render(<SelectorPuntos onCambiar={vi.fn()} />)
    PUNTOS_FIBONACCI.forEach((p: number) => {
      expect(screen.getByRole('button', { name: String(p) })).toHaveAttribute('aria-pressed', 'false')
    })
  })
})
