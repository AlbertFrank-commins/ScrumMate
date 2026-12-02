import { render, screen, within } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import type { Tablero } from '../../api/tipos'
import TableroKanban from './TableroKanban'

const tablero: Tablero = {
  sprintId: 's-1',
  // Orden distinto al del tablero a propósito: el componente debe respetar COLUMNAS_KANBAN.
  columnas: [
    { estado: 'Hecho', puntos: 0, historias: [] },
    {
      estado: 'EnProgreso',
      puntos: 5,
      historias: [
        { id: 'h-3', titulo: 'Tablero Kanban', prioridad: 'Alta', estado: 'EnProgreso', ordenBacklog: 2, puntos: 5, asignadoAId: 'u-2' },
      ],
    },
    {
      estado: 'EnRevision',
      puntos: 2,
      historias: [{ id: 'h-4', titulo: 'Registrar usuario', prioridad: 'Media', estado: 'EnRevision', ordenBacklog: 3, puntos: 2 }],
    },
  ],
}

describe('TableroKanban', () => {
  it('muestra las 4 columnas en orden, aunque falte alguna en la respuesta', () => {
    render(<TableroKanban tablero={tablero} onMover={vi.fn()} />)
    const titulos = screen.getAllByRole('heading', { level: 3 }).map((h) => h.textContent?.replace(/\s*\(\d+\)$/, ''))
    expect(titulos).toEqual(['Por hacer', 'En progreso', 'En revisión', 'Hecho'])
  })

  it('muestra contador, puntos y tarjetas de cada columna', () => {
    render(<TableroKanban tablero={tablero} onMover={vi.fn()} miembrosNombres={{ 'u-2': 'Albert García' }} />)
    const enProgreso = screen.getByRole('region', { name: /En progreso/ })
    expect(within(enProgreso).getByText('5 pts')).toBeInTheDocument()
    expect(within(enProgreso).getByText('Tablero Kanban')).toBeInTheDocument()
    expect(within(enProgreso).getByLabelText('Asignado a Albert García')).toHaveTextContent('AG')
    expect(within(screen.getByRole('region', { name: /Por hacer/ })).getByText('0 pts')).toBeInTheDocument()
  })

  it('abre la historia al hacer clic en la tarjeta', () => {
    const onAbrir = vi.fn()
    render(<TableroKanban tablero={tablero} onMover={vi.fn()} onAbrirHistoria={onAbrir} />)
    screen.getByRole('button', { name: 'Ver detalle de historia: Registrar usuario' }).click()
    expect(onAbrir).toHaveBeenCalledWith('h-4')
  })
})
