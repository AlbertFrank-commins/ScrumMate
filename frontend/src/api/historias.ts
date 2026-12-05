import type { CrearHistoriaDto, Criterio, Epica, EstadoHistoria, Historia, HistoriaDetalle } from './tipos'
import { cliente } from './cliente'

/** GET /proyectos/{id}/epicas */
export async function listarEpicas(proyectoId: string): Promise<Epica[]> {
  const { data } = await cliente.get<Epica[]>(`/proyectos/${proyectoId}/epicas`)
  return data
}

/** POST /proyectos/{id}/epicas */
export async function crearEpica(proyectoId: string, titulo: string, color: string): Promise<Epica> {
  const { data } = await cliente.post<Epica>(`/proyectos/${proyectoId}/epicas`, { titulo, color })
  return data
}

/** GET /proyectos/{id}/historias */
export async function listarBacklog(proyectoId: string): Promise<Historia[]> {
  const { data } = await cliente.get<Historia[]>(`/proyectos/${proyectoId}/historias`)
  return data
}

/** GET /historias/{id} */
export async function obtener(historiaId: string): Promise<HistoriaDetalle> {
  const { data } = await cliente.get<HistoriaDetalle>(`/historias/${historiaId}`)
  return data
}

/** POST /proyectos/{id}/historias */
export async function crear(proyectoId: string, dto: CrearHistoriaDto): Promise<Historia> {
  const { data } = await cliente.post<Historia>(`/proyectos/${proyectoId}/historias`, dto)
  return data
}

/** PUT /historias/{id} */
export async function actualizar(historiaId: string, dto: CrearHistoriaDto): Promise<void> {
  await cliente.put(`/historias/${historiaId}`, dto)
}

/** DELETE /historias/{id} */
export async function eliminar(historiaId: string): Promise<void> {
  await cliente.delete(`/historias/${historiaId}`)
}

/** PATCH /historias/{id}/estimacion */
export async function estimar(historiaId: string, puntos: number): Promise<void> {
  await cliente.patch(`/historias/${historiaId}/estimacion`, { puntos })
}

/** PATCH /historias/{id}/estado */
export async function cambiarEstado(historiaId: string, nuevoEstado: EstadoHistoria): Promise<void> {
  await cliente.patch(`/historias/${historiaId}/estado`, { nuevoEstado })
}

/** PATCH /historias/{id}/asignacion */
export async function asignar(historiaId: string, usuarioId: string | null): Promise<void> {
  await cliente.patch(`/historias/${historiaId}/asignacion`, { usuarioId })
}

/** POST /historias/{id}/criterios */
export async function agregarCriterio(
  historiaId: string,
  dado: string,
  cuando: string,
  entonces: string,
): Promise<Criterio> {
  const { data } = await cliente.post<Criterio>(`/historias/${historiaId}/criterios`, { dado, cuando, entonces })
  return data
}

/** PATCH /criterios/{id} */
export async function marcarCriterio(criterioId: string, cumplido: boolean): Promise<void> {
  await cliente.patch(`/criterios/${criterioId}`, { cumplido })
}

/** PUT /proyectos/{id}/backlog/orden */
export async function reordenar(proyectoId: string, historiaIds: string[]): Promise<void> {
  await cliente.put(`/proyectos/${proyectoId}/backlog/orden`, { historiaIds })
}
