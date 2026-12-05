import { Navigate, Outlet } from 'react-router-dom'
import { useSesionStore } from '../store/sesionStore'

/** Redirige a /login si no hay sesión. */
export default function RutaProtegida() {
  const token = useSesionStore((state) => state.token)
  if (!token) {
    return <Navigate to="/login" replace />
  }
  return <Outlet />
}
