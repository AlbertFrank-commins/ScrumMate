import type { Burndown, Velocidad } from './tipos'
import { cliente } from './cliente'

/** GET /sprints/{id}/burndown */
export async function burndown(sprintId: string): Promise<Burndown> {
  const { data } = await cliente.get<Burndown>(`/sprints/${sprintId}/burndown`)
  return data
}

/** GET /proyectos/{id}/velocidad */
export async function velocidad(proyectoId: string): Promise<Velocidad[]> {
  const { data } = await cliente.get<Velocidad[]>(`/proyectos/${proyectoId}/velocidad`)
  return data
}
