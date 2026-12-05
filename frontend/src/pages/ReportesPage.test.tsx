import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen, within } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { beforeEach, describe, expect, it } from 'vitest'
import { resetBacklogData } from '../mocks/handlers'
import { server } from '../mocks/server'
import GraficoBurndown from '../components/reportes/GraficoBurndown'
import GraficoVelocidad from '../components/reportes/GraficoVelocidad'
import ReportesPage from './ReportesPage'

function abrir() {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter initialEntries={['/proyectos/1/reportes']}>
        <Routes>
          <Route path="/proyectos/:id/reportes" element={<ReportesPage />} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  )
}

beforeEach(() => resetBacklogData())

describe('ReportesPage', () => {
  it('muestra indicadores del sprint activo y la velocidad promedio de los cerrados', async () => {
    abrir()
    expect(await screen.findByRole('heading', { name: 'Reportes' })).toBeInTheDocument()
    expect(screen.getByRole('combobox', { name: 'Sprint' })).toHaveValue('s-1')
    expect(screen.getByText('7 pts')).toBeInTheDocument() // comprometidos del Sprint 1
    expect(await screen.findByText('8 pts')).toBeInTheDocument() // velocidad promedio (Sprint 0)
  })

  it('muestra burndown, velocidad e historias por estado', async () => {
    abrir()
    const burndown = await screen.findByRole('table', { name: /Burndown/ })
    expect(within(burndown).getAllByRole('row')).toHaveLength(1 + 8) // 7 días de sprint + encabezado
    const velocidad = await screen.findByRole('table', { name: /Velocidad/ })
    expect(within(velocidad).getByRole('cell', { name: 'Sprint 0' })).toBeInTheDocument()

    const porEstado = await screen.findByRole('region', { name: 'Historias por estado' })
    expect(within(porEstado).getByText('En revisión')).toBeInTheDocument()
  })

  it('permite elegir un sprint cerrado y oculta historias por estado', async () => {
    abrir()
    fireEvent.change(await screen.findByRole('combobox', { name: 'Sprint' }), { target: { value: 's-0' } })
    expect(screen.getByRole('combobox', { name: 'Sprint' })).toHaveValue('s-0')
    expect(screen.queryByRole('region', { name: 'Historias por estado' })).not.toBeInTheDocument()
  })

  it('muestra un estado vacío si ningún sprint se ha iniciado', async () => {
    server.use(http.get('/api/v1/proyectos/:id/sprints', () => HttpResponse.json([])))
    abrir()
    expect(await screen.findByText('Todavía no hay datos para reportar')).toBeInTheDocument()
  })

  it('muestra error si fallan los sprints', async () => {
    server.use(
      http.get('/api/v1/proyectos/:id/sprints', () => HttpResponse.json({ title: 'Error', status: 500 }, { status: 500 })),
    )
    abrir()
    expect(await screen.findByRole('alert')).toHaveTextContent(/Error al cargar los reportes/)
  })
})

describe('Gráficos', () => {
  it('GraficoBurndown muestra — en los días sin datos reales', () => {
    render(
      <GraficoBurndown
        datos={{
          sprintId: 's',
          puntos: [
            { fecha: '2026-11-23', puntosIdeales: 7, puntosRestantes: 7 },
            { fecha: '2026-11-24', puntosIdeales: 6 },
          ],
        }}
      />,
    )
    const filas = screen.getAllByRole('row')
    expect(within(filas[2]).getByText('—')).toBeInTheDocument()
  })

  it('los gráficos muestran estado vacío sin datos', () => {
    render(
      <>
        <GraficoBurndown datos={{ sprintId: 's', puntos: [] }} />
        <GraficoVelocidad datos={[]} />
      </>,
    )
    expect(screen.getByText('El sprint todavía no tiene datos de avance.')).toBeInTheDocument()
    expect(screen.getByText('Aún no hay sprints iniciados para medir la velocidad.')).toBeInTheDocument()
  })
})
