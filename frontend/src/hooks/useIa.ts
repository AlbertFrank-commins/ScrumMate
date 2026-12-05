import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useCallback, useEffect, useRef, useState } from 'react'
import * as iaApi from '../api/ia'

// Todo lo que devuelve la IA es solo una sugerencia: nada se guarda hasta aceptarla (RN-10).

export function useGenerarHistorias(proyectoId: string) {
  return useMutation({ mutationFn: (idea: string) => iaApi.generarHistorias(proyectoId, idea) })
}

export function useGenerarCriterios(historiaId: string) {
  return useMutation({ mutationFn: () => iaApi.generarCriterios(historiaId) })
}

export function useSugerirEstimacion(historiaId: string) {
  return useMutation({ mutationFn: () => iaApi.sugerirEstimacion(historiaId) })
}

export function useResumirSprint(sprintId: string) {
  return useMutation({ mutationFn: () => iaApi.resumirSprint(sprintId) })
}

/** Al aceptar, la API guarda los datos: se recargan backlog, historia y tablero. */
export function useAceptarSugerencia() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ sugerenciaId, salidaEditadaJson }: { sugerenciaId: string; salidaEditadaJson?: string }) =>
      iaApi.aceptarSugerencia(sugerenciaId, salidaEditadaJson),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: ['backlog'] })
      void qc.invalidateQueries({ queryKey: ['historia'] })
      void qc.invalidateQueries({ queryKey: ['tablero'] })
    },
  })
}

export interface MensajeChat {
  id: number
  rol: 'usuario' | 'asistente'
  texto: string
}

/** Conversación con el asistente; la respuesta se pinta a medida que llega por SSE. */
export function useChat(proyectoId: string) {
  const [mensajes, setMensajes] = useState<MensajeChat[]>([])
  const [respondiendo, setRespondiendo] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const controlador = useRef<AbortController | null>(null)
  const siguienteId = useRef(1)

  useEffect(() => () => controlador.current?.abort(), [])

  const enviar = useCallback(
    async (pregunta: string) => {
      const texto = pregunta.trim()
      if (!texto || respondiendo) return
      const idUsuario = siguienteId.current++
      const idAsistente = siguienteId.current++
      setError(null)
      setRespondiendo(true)
      setMensajes((m) => [
        ...m,
        { id: idUsuario, rol: 'usuario', texto },
        { id: idAsistente, rol: 'asistente', texto: '' },
      ])

      controlador.current = new AbortController()
      try {
        await iaApi.chat(
          proyectoId,
          texto,
          (fragmento) =>
            setMensajes((m) => m.map((x) => (x.id === idAsistente ? { ...x, texto: x.texto + fragmento } : x))),
          controlador.current.signal,
        )
      } catch (e) {
        if (!(e instanceof DOMException && e.name === 'AbortError')) {
          setError(e instanceof Error ? e.message : 'El asistente no pudo responder.')
          setMensajes((m) => m.filter((x) => x.id !== idAsistente || x.texto))
        }
      } finally {
        setRespondiendo(false)
        controlador.current = null
      }
    },
    [proyectoId, respondiendo],
  )

  const detener = useCallback(() => controlador.current?.abort(), [])

  return { mensajes, enviar, detener, respondiendo, error }
}
