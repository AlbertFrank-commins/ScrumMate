import { DURACION_TOAST_MS, MAXIMO_TOASTS, useToastStore } from './toastStore'

describe('toastStore', () => {
  beforeEach(() => {
    vi.useFakeTimers()
    useToastStore.getState().limpiarToasts()
  })

  afterEach(() => {
    useToastStore.getState().limpiarToasts()
    vi.useRealTimers()
  })

  it('cierra solo un aviso de éxito al pasar su duración', () => {
    useToastStore.getState().mostrarToast('Guardado', 'exito')
    expect(useToastStore.getState().toasts).toHaveLength(1)

    vi.advanceTimersByTime(DURACION_TOAST_MS.exito - 1)
    expect(useToastStore.getState().toasts).toHaveLength(1)

    vi.advanceTimersByTime(1)
    expect(useToastStore.getState().toasts).toHaveLength(0)
  })

  it('deja los errores visibles más tiempo que los avisos de éxito', () => {
    useToastStore.getState().mostrarToast('Falló', 'error')
    vi.advanceTimersByTime(DURACION_TOAST_MS.exito)
    expect(useToastStore.getState().toasts).toHaveLength(1)

    vi.advanceTimersByTime(DURACION_TOAST_MS.error - DURACION_TOAST_MS.exito)
    expect(useToastStore.getState().toasts).toHaveLength(0)
  })

  it('muestra como máximo tres avisos y descarta el más viejo', () => {
    for (let i = 1; i <= MAXIMO_TOASTS + 1; i++) {
      useToastStore.getState().mostrarToast(`Aviso ${i}`)
    }
    const mensajes = useToastStore.getState().toasts.map((t) => t.mensaje)
    expect(mensajes).toEqual(['Aviso 2', 'Aviso 3', 'Aviso 4'])
  })

  it('limpiarToasts quita todos los avisos', () => {
    useToastStore.getState().mostrarToast('Uno', 'error')
    useToastStore.getState().mostrarToast('Dos')
    useToastStore.getState().limpiarToasts()
    expect(useToastStore.getState().toasts).toHaveLength(0)
  })
})
