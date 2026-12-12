import { create } from 'zustand'

export interface ToastItem {
  id: string
  mensaje: string
  tipo: 'exito' | 'error'
}

interface ToastState {
  toasts: ToastItem[]
  mostrarToast: (mensaje: string, tipo?: 'exito' | 'error') => void
  cerrarToast: (id: string) => void
  limpiarToasts: () => void
}

/** Tiempo que cada aviso queda visible: los errores un poco más para que se alcancen a leer. */
export const DURACION_TOAST_MS = { exito: 5000, error: 8000 } as const

/** Máximo de avisos a la vez; al pasar el límite se descarta el más viejo. */
export const MAXIMO_TOASTS = 3

const temporizadores = new Map<string, ReturnType<typeof setTimeout>>()

function cancelarTemporizador(id: string) {
  const temporizador = temporizadores.get(id)
  if (temporizador) {
    clearTimeout(temporizador)
    temporizadores.delete(id)
  }
}

export const useToastStore = create<ToastState>((set, get) => ({
  toasts: [],
  mostrarToast: (mensaje, tipo = 'exito') => {
    const id = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`
    set((state) => {
      const toasts = [...state.toasts, { id, mensaje, tipo }]
      const sobrantes = toasts.slice(0, Math.max(0, toasts.length - MAXIMO_TOASTS))
      sobrantes.forEach((toast) => cancelarTemporizador(toast.id))
      return { toasts: toasts.slice(sobrantes.length) }
    })
    temporizadores.set(
      id,
      setTimeout(() => get().cerrarToast(id), DURACION_TOAST_MS[tipo]),
    )
  },
  cerrarToast: (id) => {
    cancelarTemporizador(id)
    set((state) => ({
      toasts: state.toasts.filter((toast) => toast.id !== id),
    }))
  },
  limpiarToasts: () => {
    temporizadores.forEach((temporizador) => clearTimeout(temporizador))
    temporizadores.clear()
    set({ toasts: [] })
  },
}))
