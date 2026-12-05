import axios from 'axios'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'

interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  errors?: Record<string, string[]>
}

export function extraerMensajeError(error: unknown): string {
  if (axios.isAxiosError<ProblemDetails>(error)) {
    const datos = error.response?.data
    if (datos?.detail) return datos.detail
    if (datos?.title) return datos.title
  }
  if (error instanceof Error && error.message) {
    return error.message
  }
  return 'Ocurrió un error inesperado.'
}

/** Instancia única de Axios para toda la app. */
export const cliente = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api/v1',
  headers: { 'Content-Type': 'application/json' },
})

cliente.interceptors.request.use((config) => {
  const token = useSesionStore.getState().token
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

cliente.interceptors.response.use(
  (respuesta) => respuesta,
  (error) => {
    if (axios.isAxiosError<ProblemDetails>(error)) {
      const estado = error.response?.status
      const datos = error.response?.data
      const mensaje = datos?.title ?? datos?.detail

      if (estado === 401) {
        useSesionStore.getState().cerrarSesion()
        const rutaActual = typeof window !== 'undefined' ? window.location.pathname : ''
        if (rutaActual !== '/login' && rutaActual !== '/registro') {
          window.history.pushState({}, '', '/login')
        }
      }

      if (mensaje) {
        useToastStore.getState().mostrarToast(mensaje, 'error')
      }
    }
    return Promise.reject(error)
  },
)
