import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'
import LoginPage from './LoginPage'
import NoEncontradoPage from './NoEncontradoPage'
import RegistroPage from './RegistroPage'

describe('Páginas de autenticación y 404', () => {
  beforeEach(() => {
    useSesionStore.getState().cerrarSesion()
    useToastStore.getState().limpiarToasts()
  })

  it('LoginPage valida campos obligatorios y muestra error ante credenciales inválidas', async () => {
    render(
      <MemoryRouter initialEntries={['/login']}>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
        </Routes>
      </MemoryRouter>,
    )

    fireEvent.click(screen.getByRole('button', { name: 'Iniciar sesión' }))
    expect(await screen.findByText('El correo es obligatorio')).toBeInTheDocument()
    expect(screen.getByText('La contraseña es obligatoria')).toBeInTheDocument()

    fireEvent.change(screen.getByLabelText('Correo electrónico'), {
      target: { value: 'error@scrummate.local' },
    })
    fireEvent.change(screen.getByLabelText('Contraseña'), {
      target: { value: 'incorrecta' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Iniciar sesión' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Correo o contraseña incorrectos.')
  })

  it('LoginPage guarda la sesión y redirige a /proyectos al iniciar sesión', async () => {
    render(
      <MemoryRouter initialEntries={['/login']}>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/proyectos" element={<p>Lista de proyectos</p>} />
        </Routes>
      </MemoryRouter>,
    )

    fireEvent.change(screen.getByLabelText('Correo electrónico'), {
      target: { value: 'eliana@scrummate.local' },
    })
    fireEvent.change(screen.getByLabelText('Contraseña'), {
      target: { value: '123456' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Iniciar sesión' }))

    await waitFor(() => {
      expect(screen.getByText('Lista de proyectos')).toBeInTheDocument()
    })
    expect(useSesionStore.getState().token).toBe('jwt-demo-token')
  })

  it('RegistroPage valida contraseñas coincidentes y redirige a /login tras crear cuenta', async () => {
    render(
      <MemoryRouter initialEntries={['/registro']}>
        <Routes>
          <Route path="/registro" element={<RegistroPage />} />
          <Route path="/login" element={<LoginPage />} />
        </Routes>
      </MemoryRouter>,
    )

    fireEvent.change(screen.getByLabelText('Nombre completo'), {
      target: { value: 'Eliana Montero' },
    })
    fireEvent.change(screen.getByLabelText('Correo electrónico'), {
      target: { value: 'eliana@scrummate.local' },
    })
    fireEvent.change(screen.getByLabelText('Contraseña'), {
      target: { value: '123456' },
    })
    fireEvent.change(screen.getByLabelText('Confirmar contraseña'), {
      target: { value: '654321' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }))

    expect(await screen.findByText('Las contraseñas no coinciden')).toBeInTheDocument()

    fireEvent.change(screen.getByLabelText('Confirmar contraseña'), {
      target: { value: '123456' },
    })
    fireEvent.click(screen.getByRole('button', { name: 'Crear cuenta' }))

    expect(
      await screen.findByText('Cuenta creada correctamente. Ya puedes iniciar sesión.'),
    ).toBeInTheDocument()
  })

  it('NoEncontradoPage muestra 404 y enlace a /proyectos', () => {
    render(
      <MemoryRouter>
        <NoEncontradoPage />
      </MemoryRouter>,
    )

    expect(screen.getByText('Página no encontrada')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Volver a proyectos' })).toHaveAttribute(
      'href',
      '/proyectos',
    )
  })
})
