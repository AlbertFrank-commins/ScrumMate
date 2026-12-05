import type { CrearSprintDto, Sprint, Tablero } from './tipos'
import { cliente } from './cliente'

/** GET /proyectos/{id}/sprints */
export async function listar(proyectoId: string): Promise<Sprint[]> {
  const { data } = await cliente.get<Sprint[]>(`/proyectos/${proyectoId}/sprints`)
  return data
}

/** GET /sprints/{id} */
export async function obtener(sprintId: string): Promise<Sprint> {
  const { data } = await cliente.get<Sprint>(`/sprints/${sprintId}`)
  return data
}

/** POST /proyectos/{id}/sprints */
export async function crear(proyectoId: string, dto: CrearSprintDto): Promise<string> {
  const { data } = await cliente.post<string>(`/proyectos/${proyectoId}/sprints`, dto)
  return data
}

/** POST /sprints/{id}/iniciar */
export async function iniciar(sprintId: string): Promise<void> {
  await cliente.post(`/sprints/${sprintId}/iniciar`)
}

/** POST /sprints/{id}/cerrar */
export async function cerrar(sprintId: string): Promise<void> {
  await cliente.post(`/sprints/${sprintId}/cerrar`)
}

/** POST /sprints/{id}/historias/{historiaId} */
export async function agregarHistoria(sprintId: string, historiaId: string): Promise<void> {
  await cliente.post(`/sprints/${sprintId}/historias/${historiaId}`)
}

/** DELETE /sprints/{id}/historias/{historiaId} */
export async function quitarHistoria(sprintId: string, historiaId: string): Promise<void> {
  await cliente.delete(`/sprints/${sprintId}/historias/${historiaId}`)
}

/** GET /sprints/{id}/tablero */
export async function obtenerTablero(sprintId: string): Promise<Tablero> {
  const { data } = await cliente.get<Tablero>(`/sprints/${sprintId}/tablero`)
  return data
}
