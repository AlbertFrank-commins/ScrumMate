import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import * as historiasApi from '../api/historias'
import * as sprintsApi from '../api/sprints'
import type { EstadoHistoria, Tablero } from '../api/tipos'

export function useTablero(sprintId: string) {
  return useQuery({
    queryKey: ['tablero', sprintId],
    queryFn: () => sprintsApi.obtenerTablero(sprintId),
    enabled: Boolean(sprintId),
  })
}

/** Devuelve un tablero nuevo con la historia movida a la columna `estado` y los puntos recalculados. */
export function moverEnTablero(tablero: Tablero, historiaId: string, estado: EstadoHistoria): Tablero {
  const historia = tablero.columnas.flatMap((c) => c.historias).find((h) => h.id === historiaId)
  if (!historia || historia.estado === estado) return tablero

  const movida = { ...historia, estado }
  return {
    ...tablero,
    columnas: tablero.columnas.map((columna) => {
      const historias =
        columna.estado === estado
          ? [...columna.historias, movida]
          : columna.historias.filter((h) => h.id !== historiaId)
      return { ...columna, historias, puntos: historias.reduce((s, h) => s + (h.puntos ?? 0), 0) }
    }),
  }
}

interface MoverVariables {
  historiaId: string
  estado: EstadoHistoria
}

/**
 * Mueve una tarjeta con actualización optimista.
 * Si la API rechaza el cambio (p. ej. 409 por RN-07) se restaura el tablero anterior;
 * el interceptor de `cliente` ya muestra el mensaje de error.
 */
export function useMoverHistoria(proyectoId: string, sprintId: string) {
  const qc = useQueryClient()
  const clave = ['tablero', sprintId]

  return useMutation({
    mutationFn: ({ historiaId, estado }: MoverVariables) => historiasApi.cambiarEstado(historiaId, estado),
    onMutate: async ({ historiaId, estado }) => {
      await qc.cancelQueries({ queryKey: clave })
      const anterior = qc.getQueryData<Tablero>(clave)
      if (anterior) qc.setQueryData<Tablero>(clave, moverEnTablero(anterior, historiaId, estado))
      return { anterior }
    },
    onError: (_error, _vars, contexto) => {
      if (contexto?.anterior) qc.setQueryData(clave, contexto.anterior)
    },
    onSettled: () => {
      void qc.invalidateQueries({ queryKey: clave })
      void qc.invalidateQueries({ queryKey: ['sprints', proyectoId] })
    },
  })
}
