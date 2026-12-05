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

export const useToastStore = create<ToastState>((set) => ({
  toasts: [],
  mostrarToast: (mensaje, tipo = 'exito') => {
    const id = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`
    set((state) => ({
      toasts: [...state.toasts, { id, mensaje, tipo }],
    }))
  },
  cerrarToast: (id) =>
    set((state) => ({
      toasts: state.toasts.filter((toast) => toast.id !== id),
    })),
  limpiarToasts: () => set({ toasts: [] }),
}))
