import { render, screen } from '@testing-library/react'
import { describe, it, expect, beforeEach } from 'vitest'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { server } from '../mocks/server'
import { http, HttpResponse } from 'msw'
import BacklogPage from './BacklogPage'
import { resetBacklogData } from '../mocks/handlers'

function wrapper({ children }: { children: React.ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter initialEntries={['/proyectos/1/backlog']}>
        <Routes>
          <Route path="/proyectos/:id/backlog" element={children} />
          <Route path="/proyectos/:id/historias/:historiaId" element={<div>Detalle</div>} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>
  )
}

describe('BacklogPage', () => {
  beforeEach(() => { resetBacklogData() })

  it('muestra spinner mientras carga', () => {
    render(<BacklogPage />, { wrapper })
    expect(screen.getByRole('status')).toBeInTheDocument()
  })

  it('lista las historias del backlog', async () => {
    render(<BacklogPage />, { wrapper })
    expect(await screen.findByText('Iniciar sesión')).toBeInTheDocument()
    expect(await screen.findByText('Crear historia')).toBeInTheDocument()
  })

  it('muestra error si falla la API', async () => {
    server.use(
      http.get('/api/v1/proyectos/:id/historias', () =>
        HttpResponse.json({ title: 'Error', status: 500 }, { status: 500 }),
      ),
    )
    render(<BacklogPage />, { wrapper })
    expect(await screen.findByRole('alert')).toHaveTextContent(/error/i)
  })
})
