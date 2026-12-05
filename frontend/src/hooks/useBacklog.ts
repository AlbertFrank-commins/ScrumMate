import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import * as historiasApi from '../api/historias'
import type { CrearHistoriaDto } from '../api/tipos'

export function useEpicas(proyectoId: string) {
  return useQuery({ queryKey: ['epicas', proyectoId], queryFn: () => historiasApi.listarEpicas(proyectoId) })
}

export function useBacklog(proyectoId: string) {
  return useQuery({ queryKey: ['backlog', proyectoId], queryFn: () => historiasApi.listarBacklog(proyectoId) })
}

export function useHistoria(historiaId: string) {
  return useQuery({ queryKey: ['historia', historiaId], queryFn: () => historiasApi.obtener(historiaId) })
}

export function useCrearHistoria(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CrearHistoriaDto) => historiasApi.crear(proyectoId, dto),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['backlog', proyectoId] }) },
  })
}

export function useActualizarHistoria(historiaId: string, proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CrearHistoriaDto) => historiasApi.actualizar(historiaId, dto),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['historia', historiaId] })
      qc.invalidateQueries({ queryKey: ['backlog', proyectoId] })
    },
  })
}

export function useEliminarHistoria(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (historiaId: string) => historiasApi.eliminar(historiaId),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['backlog', proyectoId] }) },
  })
}

export function useEstimar(historiaId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (puntos: number) => historiasApi.estimar(historiaId, puntos),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['historia', historiaId] }) },
  })
}

export function useAsignar(historiaId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (usuarioId: string | null) => historiasApi.asignar(historiaId, usuarioId),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['historia', historiaId] }) },
  })
}

export function useAgregarCriterio(historiaId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ dado, cuando, entonces }: { dado: string; cuando: string; entonces: string }) =>
      historiasApi.agregarCriterio(historiaId, dado, cuando, entonces),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['historia', historiaId] }) },
  })
}

export function useMarcarCriterio(historiaId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ criterioId, cumplido }: { criterioId: string; cumplido: boolean }) =>
      historiasApi.marcarCriterio(criterioId, cumplido),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['historia', historiaId] }) },
  })
}

export function useReordenarBacklog(proyectoId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (historiaIds: string[]) => historiasApi.reordenar(proyectoId, historiaIds),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['backlog', proyectoId] }) },
  })
}
