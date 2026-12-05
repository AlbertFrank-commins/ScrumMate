import { useMutation, useQuery, useQueryClient, type QueryClient } from '@tanstack/react-query'
import * as sprintsApi from '../api/sprints'
import type { CrearSprintDto } from '../api/tipos'

export function useSprints(proyectoId: string) {
  return useQuery({
    queryKey: ['sprints', proyectoId],
    queryFn: () => sprintsApi.listar(proyectoId),
    enabled: Boolean(proyectoId),
  })
}

/** Un cambio de sprint afecta la lista de sprints, el backlog y el tablero. */
function invalidarSprint(qc: QueryClient, proyectoId: string, sprintId?: string) {
  void qc.invalidateQueries({ queryKey: ['sprints', proyectoId] })
  void qc.invalidateQueries({ queryKey: ['backlog', proyectoId] })
  if (sprintId) void qc.invalidateQueries({ queryKey: ['tablero', sprintId] })
}

export function useCrearSprint(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CrearSprintDto) => sprintsApi.crear(proyectoId, dto),
    onSuccess: () => invalidarSprint(qc, proyectoId),
  })
}

export function useIniciarSprint(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (sprintId: string) => sprintsApi.iniciar(sprintId),
    onSuccess: (_d, sprintId) => invalidarSprint(qc, proyectoId, sprintId),
  })
}

export function useCerrarSprint(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (sprintId: string) => sprintsApi.cerrar(sprintId),
    onSuccess: (_d, sprintId) => invalidarSprint(qc, proyectoId, sprintId),
  })
}

export function useAgregarHistoriaASprint(proyectoId: string, sprintId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (historiaId: string) => sprintsApi.agregarHistoria(sprintId, historiaId),
    onSuccess: () => invalidarSprint(qc, proyectoId, sprintId),
  })
}

export function useQuitarHistoriaDeSprint(proyectoId: string, sprintId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (historiaId: string) => sprintsApi.quitarHistoria(sprintId, historiaId),
    onSuccess: () => invalidarSprint(qc, proyectoId, sprintId),
  })
}
