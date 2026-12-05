import { fireEvent, render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { useProyectoStore } from '../../store/proyectoStore'
import { useSesionStore } from '../../store/sesionStore'
import BarraLateral from './BarraLateral'

describe('BarraLateral', () => {
  beforeEach(() => {
    useSesionStore
      .getState()
      .iniciarSesion('token-demo', {
        id: 'u-1',
        nombre: 'Eliana Montero',
        email: 'eliana@test.com',
      })
    useProyectoStore.getState().seleccionarProyecto('1', 'ProductOwner')
  })

  it('muestra enlaces de navegación del proyecto y Configuración solo al Product Owner', () => {
    const { rerender } = render(
      <MemoryRouter initialEntries={['/proyectos/1/backlog']}>
        <Routes>
          <Route
            path="/proyectos/:id/*"
            element={<BarraLateral proyectoNombre="ScrumMate" rolActual="ProductOwner" />}
          />
        </Routes>
      </MemoryRouter>,
    )

    expect(screen.getByText('ScrumMate')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Backlog' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Tablero' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Configuración' })).toBeInTheDocument()
    expect(screen.getByText('EM')).toBeInTheDocument()

    useProyectoStore.getState().seleccionarProyecto('1', 'Desarrollador')
    rerender(
      <MemoryRouter initialEntries={['/proyectos/1/backlog']}>
        <Routes>
          <Route
            path="/proyectos/:id/*"
            element={<BarraLateral proyectoNombre="ScrumMate" rolActual="Desarrollador" />}
          />
        </Routes>
      </MemoryRouter>,
    )

    expect(screen.queryByRole('link', { name: 'Configuración' })).not.toBeInTheDocument()
  })

  it('cierra sesión y navega a /login al pulsar Cerrar sesión', () => {
    render(
      <MemoryRouter initialEntries={['/proyectos/1/backlog']}>
        <Routes>
          <Route
            path="/proyectos/:id/*"
            element={<BarraLateral proyectoNombre="ScrumMate" rolActual="ProductOwner" />}
          />
          <Route path="/login" element={<p>Login</p>} />
        </Routes>
      </MemoryRouter>,
    )

    fireEvent.click(screen.getByRole('button', { name: 'Cerrar sesión' }))
    expect(useSesionStore.getState().token).toBeNull()
    expect(screen.getByText('Login')).toBeInTheDocument()
  })
})
