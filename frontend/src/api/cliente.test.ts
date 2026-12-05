import { obtenerYo } from './auth'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'

describe('cliente HTTP', () => {
  beforeEach(() => {
    useSesionStore.getState().cerrarSesion()
    useToastStore.getState().limpiarToasts()
  })

  it('agrega el token Bearer cuando hay sesión iniciada', async () => {
    useSesionStore
      .getState()
      .iniciarSesion('jwt-123', { id: 'u-1', nombre: 'Eliana', email: 'eliana@test.com' })

    const usuario = await obtenerYo()
    expect(usuario.nombre).toBe('Eliana Montero')
  })

  it('cierra sesión y muestra toast con ProblemDetails ante 401', async () => {
    await expect(obtenerYo()).rejects.toThrow()

    expect(useSesionStore.getState().token).toBeNull()
    expect(useToastStore.getState().toasts).toEqual(
      expect.arrayContaining([
        expect.objectContaining({
          mensaje: 'Sesión expirada',
          tipo: 'error',
        }),
      ]),
    )
  })
})
