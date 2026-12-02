import { render, screen } from '@testing-library/react'
import { describe, it, expect } from 'vitest'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { server } from '../mocks/server'
import { http, HttpResponse } from 'msw'
import HistoriaDetallePage from './HistoriaDetallePage'

function wrapper({ children }: { children: React.ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter initialEntries={['/proyectos/1/historias/h-1']}>
        <Routes>
          <Route path="/proyectos/:id/historias/:historiaId" element={children} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('HistoriaDetallePage', () => {
  it('muestra el título de la historia', async () => {
    render(<HistoriaDetallePage />, { wrapper })
    expect(await screen.findByText('Iniciar sesión')).toBeInTheDocument()
  })

  it('muestra los criterios de aceptación', async () => {
    render(<HistoriaDetallePage />, { wrapper })
    expect(await screen.findByText(/que tengo credenciales/i)).toBeInTheDocument()
  })

  it('muestra botón de puntos con estado activo para la historia h-1', async () => {
    render(<HistoriaDetallePage />, { wrapper })
    await screen.findByText('Iniciar sesión')
    expect(screen.getByRole('button', { name: '3' })).toHaveAttribute('aria-pressed', 'true')
  })

  it('muestra error si la historia no existe', async () => {
    server.use(
      http.get('/api/v1/historias/:id', () =>
        HttpResponse.json({ title: 'No encontrada', status: 404 }, { status: 404 }),
      ),
    )
    render(<HistoriaDetallePage />, { wrapper })
    expect(await screen.findByRole('alert')).toHaveTextContent(/error/i)
  })
})
