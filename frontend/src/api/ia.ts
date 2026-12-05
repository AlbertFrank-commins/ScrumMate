import type { EstimacionSugerida, ResumenSprint, SugerenciaCriterios, SugerenciaHistorias } from './tipos'
import { cliente } from './cliente'
import { useSesionStore } from '../store/sesionStore'

/** POST /proyectos/{id}/ia/historias */
export async function generarHistorias(proyectoId: string, idea: string): Promise<SugerenciaHistorias> {
  const { data } = await cliente.post<SugerenciaHistorias>(`/proyectos/${proyectoId}/ia/historias`, { idea })
  return data
}

/** POST /historias/{id}/ia/criterios */
export async function generarCriterios(historiaId: string): Promise<SugerenciaCriterios> {
  const { data } = await cliente.post<SugerenciaCriterios>(`/historias/${historiaId}/ia/criterios`)
  return data
}

/** POST /historias/{id}/ia/estimacion */
export async function sugerirEstimacion(historiaId: string): Promise<EstimacionSugerida> {
  const { data } = await cliente.post<EstimacionSugerida>(`/historias/${historiaId}/ia/estimacion`)
  return data
}

/** POST /sprints/{id}/ia/resumen */
export async function resumirSprint(sprintId: string): Promise<ResumenSprint> {
  const { data } = await cliente.post<ResumenSprint>(`/sprints/${sprintId}/ia/resumen`)
  return data
}

/** POST /ia/sugerencias/{id}/aceptar. `salidaEditadaJson` lleva la salida con los cambios del usuario. */
export async function aceptarSugerencia(sugerenciaId: string, salidaEditadaJson?: string): Promise<void> {
  await cliente.post(`/ia/sugerencias/${sugerenciaId}/aceptar`, { salidaEditadaJson })
}

const FIN_STREAM = '[DONE]'

/** Extrae el texto de un evento SSE `data: ...`. Acepta texto plano o un string JSON. */
function textoDeEvento(evento: string): string | null {
  const lineas = evento
    .split('\n')
    .filter((l) => l.startsWith('data:'))
    .map((l) => l.slice(5).replace(/^ /, ''))
  if (lineas.length === 0) return null
  const dato = lineas.join('\n')
  if (dato === FIN_STREAM) return null
  try {
    const parseado: unknown = JSON.parse(dato)
    if (typeof parseado === 'string') return parseado
  } catch {
    // No es JSON: es el fragmento de texto tal cual.
  }
  return dato
}

/**
 * POST /proyectos/{id}/ia/chat · respuesta en streaming SSE.
 * Usa fetch + ReadableStream porque Axios no expone el stream en el navegador.
 * Cada evento `data: <fragmento>` se entrega a `onFragmento`; `data: [DONE]` cierra.
 */
export async function chat(
  proyectoId: string,
  pregunta: string,
  onFragmento: (texto: string) => void,
  signal?: AbortSignal,
): Promise<void> {
  const base = import.meta.env.VITE_API_URL ?? '/api/v1'
  const url = new URL(`${base}/proyectos/${proyectoId}/ia/chat`, window.location.origin)
  const token = useSesionStore.getState().token

  const respuesta = await fetch(url, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'text/event-stream',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: JSON.stringify({ pregunta }),
    signal,
  })

  if (!respuesta.ok) {
    let mensaje = 'El asistente no pudo responder.'
    try {
      const problema = (await respuesta.json()) as { title?: string; detail?: string }
      mensaje = problema.detail ?? problema.title ?? mensaje
    } catch {
      // Respuesta sin ProblemDetails.
    }
    throw new Error(mensaje)
  }
  if (!respuesta.body) return

  const lector = respuesta.body.pipeThrough(new TextDecoderStream()).getReader()
  let pendiente = ''
  for (;;) {
    const { value, done } = await lector.read()
    if (done) break
    pendiente += value.replace(/\r\n/g, '\n')
    const eventos = pendiente.split('\n\n')
    pendiente = eventos.pop() ?? ''
    for (const evento of eventos) {
      const texto = textoDeEvento(evento)
      if (texto) onFragmento(texto)
    }
  }
  const ultimo = textoDeEvento(pendiente)
  if (ultimo) onFragmento(ultimo)
}
