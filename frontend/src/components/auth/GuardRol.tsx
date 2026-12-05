import type { ReactNode } from 'react'
import { puede, type Accion } from '../../lib/permisos'
import { useProyectoStore } from '../../store/proyectoStore'

interface GuardRolProps {
  accion: Accion
  children: ReactNode
  fallback?: ReactNode
}

/** Muestra children solo si el rol actual puede hacer la acción; opcionalmente muestra fallback. */
export default function GuardRol({ accion, children, fallback = null }: GuardRolProps) {
  const rolActual = useProyectoStore((state) => state.rolActual)
  if (!puede(rolActual, accion)) {
    return <>{fallback}</>
  }
  return <>{children}</>
}
