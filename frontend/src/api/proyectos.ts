import { cliente } from './cliente'
import type { ProyectoDetalle, ProyectoResumen, RolProyecto } from './tipos'

/** GET /proyectos */
export async function listar(): Promise<ProyectoResumen[]> {
  const { data } = await cliente.get<ProyectoResumen[]>('/proyectos')
  return data
}

/** GET /proyectos/{id} */
export async function obtener(id: string): Promise<ProyectoDetalle> {
  const { data } = await cliente.get<ProyectoDetalle>(`/proyectos/${id}`)
  return data
}

/** POST /proyectos · la API responde `{ id }` */
export async function crear(nombre: string, descripcion?: string): Promise<string> {
  const { data } = await cliente.post<{ id: string }>('/proyectos', { nombre, descripcion })
  return data.id
}

/** PUT /proyectos/{id} */
export async function actualizar(id: string, nombre: string, descripcion?: string): Promise<void> {
  await cliente.put(`/proyectos/${id}`, { proyectoId: id, nombre, descripcion })
}

/** DELETE /proyectos/{id} */
export async function eliminar(id: string): Promise<void> {
  await cliente.delete(`/proyectos/${id}`)
}

/** POST /proyectos/{id}/miembros */
export async function agregarMiembro(id: string, email: string, rol: RolProyecto): Promise<void> {
  await cliente.post(`/proyectos/${id}/miembros`, { proyectoId: id, email, rol })
}

/** PUT /proyectos/{id}/miembros/{usuarioId} */
export async function cambiarRolMiembro(
  id: string,
  usuarioId: string,
  rol: RolProyecto,
): Promise<void> {
  await cliente.put(`/proyectos/${id}/miembros/${usuarioId}`, {
    proyectoId: id,
    usuarioId,
    rol,
  })
}

/** DELETE /proyectos/{id}/miembros/{usuarioId} */
export async function quitarMiembro(id: string, usuarioId: string): Promise<void> {
  await cliente.delete(`/proyectos/${id}/miembros/${usuarioId}`)
}
