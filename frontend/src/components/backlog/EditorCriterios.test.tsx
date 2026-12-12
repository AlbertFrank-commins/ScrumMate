import { render, screen, fireEvent } from '@testing-library/react'
import { describe, it, expect, vi } from 'vitest'
import EditorCriterios from './EditorCriterios'
import type { Criterio } from '../../api/tipos'

const criteriosMock: Criterio[] = [
  { id: 'c-1', dado: 'que el usuario tiene cuenta', cuando: 'inicia sesión', entonces: 'accede al sistema', cumplido: false },
  { id: 'c-2', dado: 'que está autenticado', cuando: 'accede al backlog', entonces: 've las historias', cumplido: true },
]

describe('EditorCriterios', () => {
  it('renderiza la lista de criterios', () => {
    render(<EditorCriterios criterios={criteriosMock} onAgregar={vi.fn()} onMarcar={vi.fn()} />)
    expect(screen.getByText(/que el usuario tiene cuenta/i)).toBeInTheDocument()
    expect(screen.getByText(/ve las historias/i)).toBeInTheDocument()
  })

  it('llama onMarcar al hacer click en checkbox', () => {
    const onMarcar = vi.fn()
    render(<EditorCriterios criterios={criteriosMock} onAgregar={vi.fn()} onMarcar={onMarcar} />)
    const checkboxes = screen.getAllByRole('checkbox')
    fireEvent.click(checkboxes[0])
    expect(onMarcar).toHaveBeenCalledWith('c-1', true)
  })

  it('llama onAgregar al enviar el formulario con datos válidos', () => {
    const onAgregar = vi.fn()
    render(<EditorCriterios criterios={[]} onAgregar={onAgregar} onMarcar={vi.fn()} />)
    fireEvent.change(screen.getByLabelText('Dado'), { target: { value: 'que tengo acceso' } })
    fireEvent.change(screen.getByLabelText('Cuando'), { target: { value: 'presiono el botón' } })
    fireEvent.change(screen.getByLabelText('Entonces'), { target: { value: 'ocurre la acción' } })
    fireEvent.click(screen.getByRole('button', { name: /agregar/i }))
    expect(onAgregar).toHaveBeenCalledWith('que tengo acceso', 'presiono el botón', 'ocurre la acción')
  })

  it('muestra error si se envía el formulario vacío', () => {
    render(<EditorCriterios criterios={[]} onAgregar={vi.fn()} onMarcar={vi.fn()} />)
    fireEvent.click(screen.getByRole('button', { name: /agregar/i }))
    expect(screen.getByRole('alert')).toHaveTextContent(/obligatorios/i)
  })

  it('sin permiso de agregar (SM o Dev) solo muestra y marca los criterios', () => {
    const onMarcar = vi.fn()
    render(<EditorCriterios criterios={criteriosMock} onAgregar={vi.fn()} onMarcar={onMarcar} puedeAgregar={false} />)
    expect(screen.queryByText(/agregar criterio/i)).not.toBeInTheDocument()
    expect(screen.queryByLabelText('Dado')).not.toBeInTheDocument()
    fireEvent.click(screen.getAllByRole('checkbox')[0])
    expect(onMarcar).toHaveBeenCalledWith('c-1', true)
  })
})
