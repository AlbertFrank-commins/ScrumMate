import { render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { useSesionStore } from '../store/sesionStore'
import RutaProtegida from './RutaProtegida'

describe('RutaProtegida', () => {
  beforeEach(() => {
    useSesionStore.getState().cerrarSesion()
  })

  it('redirige a /login cuando no hay token', () => {
    render(
      <MemoryRouter initialEntries={['/proyectos']}>
        <Routes>
          <Route path="/login" element={<p>Pantalla Login</p>} />
          <Route element={<RutaProtegida />}>
            <Route path="/proyectos" element={<p>Proyectos privados</p>} />
          </Route>
        </Routes>
      </MemoryRouter>,
    )

    expect(screen.getByText('Pantalla Login')).toBeInTheDocument()
    expect(screen.queryByText('Proyectos privados')).not.toBeInTheDocument()
  })

  it('renderiza la ruta hija cuando existe sesión', () => {
    useSesionStore
      .getState()
      .iniciarSesion('token-valido', { id: 'u-1', nombre: 'Eliana', email: 'eliana@test.com' })

    render(
      <MemoryRouter initialEntries={['/proyectos']}>
        <Routes>
          <Route path="/login" element={<p>Pantalla Login</p>} />
          <Route element={<RutaProtegida />}>
            <Route path="/proyectos" element={<p>Proyectos privados</p>} />
          </Route>
        </Routes>
      </MemoryRouter>,
    )

    expect(screen.getByText('Proyectos privados')).toBeInTheDocument()
  })
})
