import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { resetMockData } from '../mocks/handlers'
import { useProyectoStore } from '../store/proyectoStore'
import { useToastStore } from '../store/toastStore'
import ConfiguracionPage from './ConfiguracionPage'

function renderConfiguracion() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  })
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={['/proyectos/1/configuracion']}>
        <Routes>
          <Route path="/proyectos/:id/configuracion" element={<ConfiguracionPage />} />
          <Route path="/proyectos" element={<p>Mis proyectos</p>} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  )
}

describe('ConfiguracionPage', () => {
  beforeEach(() => {
    resetMockData()
    useToastStore.getState().limpiarToasts()
    useProyectoStore.getState().seleccionarProyecto('1', 'ProductOwner')
  })

  it('permite editar datos del proyecto y agregar un miembro', async () => {
    renderConfiguracion()

    const campoNombre = await screen.findByLabelText('Nombre del proyecto')
    expect(campoNombre).toHaveValue('ScrumMate')

    fireEvent.change(campoNombre, { target: { value: 'ScrumMate v2' } })
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    expect(await screen.findByDisplayValue('ScrumMate v2')).toBeInTheDocument()

    fireEvent.change(screen.getByLabelText('Agregar miembro por correo'), {
      target: { value: 'nuevo@scrummate.local' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Agregar miembro' }))

    expect(await screen.findByText('nuevo@scrummate.local')).toBeInTheDocument()
  })

  it('muestra error RN-09 si se intenta quitar al único Product Owner', async () => {
    renderConfiguracion()

    await screen.findByText('Eliana Montero')
    fireEvent.click(screen.getAllByRole('button', { name: 'Quitar' })[0])

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'RN-09: El proyecto debe tener al menos un Product Owner',
    )
  })
})
