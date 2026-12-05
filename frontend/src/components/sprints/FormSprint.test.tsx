import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import FormSprint from './FormSprint'

function llenar(nombre: string, inicio: string, fin: string) {
  fireEvent.change(screen.getByLabelText('Nombre'), { target: { value: nombre } })
  fireEvent.change(screen.getByLabelText('Fecha de inicio'), { target: { value: inicio } })
  fireEvent.change(screen.getByLabelText('Fecha de fin'), { target: { value: fin } })
  fireEvent.click(screen.getByRole('button', { name: 'Crear sprint' }))
}

describe('FormSprint', () => {
  it('envía el DTO limpio cuando es válido', async () => {
    const onGuardar = vi.fn()
    render(<FormSprint onGuardar={onGuardar} />)
    llenar(' Sprint 3 ', '2026-12-07', '2026-12-14')

    await waitFor(() =>
      expect(onGuardar).toHaveBeenCalledWith({
        nombre: 'Sprint 3',
        meta: undefined,
        fechaInicio: '2026-12-07',
        fechaFin: '2026-12-14',
      }),
    )
  })

  it('muestra el error de duración y no envía', async () => {
    const onGuardar = vi.fn()
    render(<FormSprint onGuardar={onGuardar} />)
    llenar('Sprint 3', '2026-12-07', '2026-12-09')

    expect(await screen.findByText('El sprint debe durar de 1 a 4 semanas')).toBeInTheDocument()
    expect(onGuardar).not.toHaveBeenCalled()
  })
})
