import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import type { ReactNode } from 'react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { beforeEach, describe, expect, it } from 'vitest'
import type { RolProyecto } from '../api/tipos'
import { resetBacklogData } from '../mocks/handlers'
import { server } from '../mocks/server'
import { useProyectoStore } from '../store/proyectoStore'
import { useToastStore } from '../store/toastStore'
import PlanificarSprintPage from './PlanificarSprintPage'
import SprintsPage from './SprintsPage'
import TableroPage from './TableroPage'

function renderEn(ruta: string, patron: string, pagina: ReactNode) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <MemoryRouter initialEntries={[ruta]}>
        <Routes>
          <Route path={patron} element={pagina} />
          <Route path="*" element={<div>Otra pantalla</div>} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  )
}

function comoRol(rol: RolProyecto) {
  useProyectoStore.setState({ proyectoActivoId: '1', rolActual: rol })
}

beforeEach(() => {
  resetBacklogData()
  useToastStore.getState().limpiarToasts()
})

describe('SprintsPage', () => {
  const abrir = () => renderEn('/proyectos/1/sprints', '/proyectos/:id/sprints', <SprintsPage />)

  it('agrupa los sprints en activo, planificados y cerrados', async () => {
    comoRol('Desarrollador')
    abrir()
    expect(await screen.findByRole('heading', { name: 'Sprint activo' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Planificados' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Cerrados' })).toBeInTheDocument()
    expect(within(screen.getByRole('article', { name: 'Sprint 1' })).getByText('0 / 7')).toBeInTheDocument()
  })

  it('un Desarrollador no ve crear ni iniciar sprint (E2E-06)', async () => {
    comoRol('Desarrollador')
    abrir()
    await screen.findByRole('article', { name: 'Sprint 2' })
    expect(screen.queryByRole('button', { name: '+ Nuevo sprint' })).not.toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Iniciar' })).not.toBeInTheDocument()
  })

  it('el Scrum Master ve el error RN-01 al iniciar un segundo sprint', async () => {
    comoRol('ScrumMaster')
    abrir()
    const sprint2 = await screen.findByRole('article', { name: 'Sprint 2' })
    fireEvent.click(within(sprint2).getByRole('button', { name: 'Iniciar' }))
    await waitFor(() =>
      expect(useToastStore.getState().toasts.map((t) => t.mensaje)).toContainEqual(expect.stringMatching(/RN-01/)),
    )
  })

  it('el Scrum Master crea un sprint', async () => {
    comoRol('ScrumMaster')
    abrir()
    fireEvent.click(await screen.findByRole('button', { name: '+ Nuevo sprint' }))
    const dialogo = screen.getByRole('dialog')
    fireEvent.change(within(dialogo).getByLabelText('Nombre'), { target: { value: 'Sprint 3' } })
    fireEvent.change(within(dialogo).getByLabelText('Fecha de inicio'), { target: { value: '2026-12-07' } })
    fireEvent.change(within(dialogo).getByLabelText('Fecha de fin'), { target: { value: '2026-12-21' } })
    fireEvent.click(within(dialogo).getByRole('button', { name: 'Crear sprint' }))

    expect(await screen.findByRole('article', { name: 'Sprint 3' })).toBeInTheDocument()
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
  })

  it('muestra el estado vacío', async () => {
    server.use(http.get('/api/v1/proyectos/:id/sprints', () => HttpResponse.json([])))
    comoRol('ScrumMaster')
    abrir()
    expect(await screen.findByText('Todavía no hay sprints')).toBeInTheDocument()
  })
})

describe('PlanificarSprintPage', () => {
  const abrir = () =>
    renderEn('/proyectos/1/sprints/s-2/planificar', '/proyectos/:id/sprints/:sprintId/planificar', <PlanificarSprintPage />)

  it('agrega una historia estimada y suma los puntos comprometidos', async () => {
    comoRol('ScrumMaster')
    abrir()
    expect(await screen.findByRole('heading', { name: 'Planificar Sprint 2' })).toBeInTheDocument()
    expect(screen.getByText('Puntos comprometidos:').querySelector('strong')).toHaveTextContent('0')

    fireEvent.click(screen.getByRole('button', { name: 'Agregar Iniciar sesión' }))

    const sprint = screen.getByRole('region', { name: 'Sprint 2' })
    expect(await within(sprint).findByText('Iniciar sesión')).toBeInTheDocument()
    expect(within(sprint).getByText('Puntos comprometidos:').querySelector('strong')).toHaveTextContent('3')
  })

  it('no permite agregar una historia sin puntos (RN-05)', async () => {
    comoRol('ScrumMaster')
    abrir()
    expect(await screen.findByRole('button', { name: 'Agregar Crear historia' })).toBeDisabled()
  })
})

describe('TableroPage', () => {
  const abrir = () => renderEn('/proyectos/1/tablero', '/proyectos/:id/tablero', <TableroPage />)

  it('muestra el Kanban del sprint activo', async () => {
    comoRol('Desarrollador')
    abrir()
    expect(await screen.findByRole('heading', { name: 'Tablero · Sprint 1' })).toBeInTheDocument()
    const enRevision = await screen.findByRole('region', { name: /En revisión/ })
    expect(within(enRevision).getByText('Registrar usuario')).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Cerrar sprint' })).not.toBeInTheDocument()
  })

  it('el Scrum Master no puede cerrar con historias En revisión (RN-06)', async () => {
    comoRol('ScrumMaster')
    abrir()
    fireEvent.click(await screen.findByRole('button', { name: 'Cerrar sprint' }))
    fireEvent.click(within(screen.getByRole('dialog')).getByRole('button', { name: 'Cerrar sprint' }))
    await waitFor(() =>
      expect(useToastStore.getState().toasts.map((t) => t.mensaje)).toContainEqual(expect.stringMatching(/RN-06/)),
    )
  })

  it('muestra un estado vacío si no hay sprint activo', async () => {
    server.use(http.get('/api/v1/proyectos/:id/sprints', () => HttpResponse.json([])))
    comoRol('Desarrollador')
    abrir()
    expect(await screen.findByText('No hay un sprint activo')).toBeInTheDocument()
  })
})
