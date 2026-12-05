import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { resetMockData } from '../mocks/handlers'
import { server } from '../mocks/server'
import { useProyectoStore } from '../store/proyectoStore'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'
import ProyectosPage from './ProyectosPage'

function renderConQuery(ui: JSX.Element) {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  })
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={['/proyectos']}>
        <Routes>
          <Route path="/proyectos" element={ui} />
          <Route path="/proyectos/:id/backlog" element={<p>Backlog del proyecto</p>} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  )
}

describe('ProyectosPage', () => {
  beforeEach(() => {
    resetMockData()
    useToastStore.getState().limpiarToasts()
    useProyectoStore.getState().limpiarProyecto()
    useSesionStore.getState().iniciarSesion('token-demo', {
      id: 'u-1',
      nombre: 'Eliana Montero',
      email: 'eliana@test.com',
    })
  })

  it('muestra proyectos, permite crear uno nuevo y abrirlo', async () => {
    renderConQuery(<ProyectosPage />)

    expect(await screen.findByText('3 miembros')).toBeInTheDocument()
    expect(screen.getByText('Proyecto demo')).toBeInTheDocument()

    fireEvent.click(screen.getByRole('button', { name: 'Nuevo proyecto' }))
    fireEvent.change(screen.getByLabelText('Nombre del proyecto'), {
      target: { value: 'Portal QA' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Crear proyecto' }))

    expect(await screen.findByText('Portal QA')).toBeInTheDocument()

    fireEvent.click(screen.getAllByRole('button', { name: 'Abrir proyecto' })[0])
    await waitFor(() => {
      expect(screen.getByText('Backlog del proyecto')).toBeInTheDocument()
    })
  })

  it('muestra estado vacío cuando no hay proyectos', async () => {
    server.use(http.get('/api/v1/proyectos', () => HttpResponse.json([])))
    renderConQuery(<ProyectosPage />)

    expect(await screen.findByText('Aún no tienes proyectos')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Crear primer proyecto' })).toBeInTheDocument()
  })

  it('muestra estado de error y permite reintentar', async () => {
    server.use(
      http.get('/api/v1/proyectos', () =>
        HttpResponse.json({ title: 'Error de servidor', status: 500 }, { status: 500 }),
      ),
    )
    renderConQuery(<ProyectosPage />)

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'No se pudieron cargar los proyectos.',
    )
    expect(screen.getByRole('button', { name: 'Reintentar' })).toBeInTheDocument()
  })
})
