import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import * as proyectosApi from '../api/proyectos'
import type { RolProyecto } from '../api/tipos'

export function useProyectos() {
  return useQuery({ queryKey: ['proyectos'], queryFn: proyectosApi.listar })
}

export function useProyecto(id: string) {
  return useQuery({
    queryKey: ['proyectos', id],
    queryFn: () => proyectosApi.obtener(id),
    enabled: Boolean(id),
  })
}

export function useCrearProyecto() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ nombre, descripcion }: { nombre: string; descripcion?: string }) =>
      proyectosApi.crear(nombre, descripcion),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}

export function useActualizarProyecto(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ nombre, descripcion }: { nombre: string; descripcion?: string }) =>
      proyectosApi.actualizar(id, nombre, descripcion),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}

export function useEliminarProyecto() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => proyectosApi.eliminar(id),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}

export function useAgregarMiembro(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ email, rol }: { email: string; rol: RolProyecto }) =>
      proyectosApi.agregarMiembro(id, email, rol),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}

export function useCambiarRolMiembro(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ usuarioId, rol }: { usuarioId: string; rol: RolProyecto }) =>
      proyectosApi.cambiarRolMiembro(id, usuarioId, rol),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}

export function useQuitarMiembro(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (usuarioId: string) => proyectosApi.quitarMiembro(id, usuarioId),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['proyectos'] })
    },
  })
}
