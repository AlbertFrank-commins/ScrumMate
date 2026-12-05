import { useEffect, useMemo } from 'react'
import { Outlet, useParams } from 'react-router-dom'
import { useProyecto, useProyectos } from '../../hooks/useProyectos'
import { useProyectoStore } from '../../store/proyectoStore'
import { useSesionStore } from '../../store/sesionStore'
import BarraLateral from './BarraLateral'

/** Layout de todas las pantallas dentro de un proyecto: barra lateral + contenido. */
export default function ProyectoLayout() {
  const { id = '' } = useParams<{ id: string }>()
  const usuario = useSesionStore((state) => state.usuario)
  const seleccionarProyecto = useProyectoStore((state) => state.seleccionarProyecto)
  const { data: proyecto } = useProyecto(id)
  const { data: proyectos } = useProyectos()

  const rolResuelto = useMemo(() => {
    if (proyecto && usuario) {
      const miembro = proyecto.miembros.find(
        (m) => m.usuarioId === usuario.id || m.email === usuario.email,
      )
      if (miembro) return miembro.rol
    }
    return proyectos?.find((p) => p.id === id)?.miRol ?? null
  }, [id, proyecto, proyectos, usuario])

  useEffect(() => {
    if (id && rolResuelto) {
      seleccionarProyecto(id, rolResuelto)
    }
  }, [id, rolResuelto, seleccionarProyecto])

  return (
    <div className="flex min-h-screen bg-fondo">
      <aside className="w-64 shrink-0 bg-lateral p-4 text-white">
        <BarraLateral proyectoNombre={proyecto?.nombre} rolActual={rolResuelto} />
      </aside>
      <main className="min-w-0 flex-1 p-8">
        <Outlet />
      </main>
    </div>
  )
}
