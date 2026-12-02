import { useEffect, useRef, useState } from 'react'
import { useChat } from '../../hooks/useIa'
import Button from '../ui/Button'
import Spinner from '../ui/Spinner'
import EtiquetaSugeridoIa from './EtiquetaSugeridoIa'

interface ChatAsistenteProps {
  proyectoId: string
}

const PREGUNTAS_SUGERIDAS = [
  '¿Cómo va el sprint activo?',
  '¿Qué historias están bloqueadas?',
  '¿Qué debería priorizar en el backlog?',
]

/**
 * Chat con respuesta en streaming y preguntas sugeridas.
 * Responsable: Eliana (Módulo B).
 */
export default function ChatAsistente({ proyectoId }: ChatAsistenteProps) {
  const { mensajes, enviar, detener, respondiendo, error } = useChat(proyectoId)
  const [pregunta, setPregunta] = useState('')
  const finRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    finRef.current?.scrollIntoView?.({ block: 'end' })
  }, [mensajes])

  function handleEnviar(texto: string) {
    if (!texto.trim()) return
    setPregunta('')
    void enviar(texto)
  }

  return (
    <section aria-label="Chat con el asistente" className="flex h-[32rem] flex-col rounded-tarjeta border border-slate-200 bg-white shadow-sm">
      <div className="flex-1 space-y-3 overflow-y-auto p-4" aria-live="polite">
        {mensajes.length === 0 && (
          <div className="py-8 text-center">
            <p className="font-medium text-slate-700">Pregunta lo que quieras sobre el proyecto</p>
            <div className="mt-4 flex flex-wrap justify-center gap-2">
              {PREGUNTAS_SUGERIDAS.map((p) => (
                <button
                  key={p}
                  type="button"
                  onClick={() => handleEnviar(p)}
                  className="rounded-full border border-purple-200 bg-purple-50 px-3 py-1 text-xs text-purple-800 hover:bg-purple-100 focus:outline-none focus:ring-2 focus:ring-primario"
                >
                  {p}
                </button>
              ))}
            </div>
          </div>
        )}

        {mensajes.map((m) =>
          m.rol === 'usuario' ? (
            <div key={m.id} className="flex justify-end">
              <p className="max-w-[80%] rounded-lg bg-primario px-3 py-2 text-sm text-white">{m.texto}</p>
            </div>
          ) : (
            <div key={m.id} className="flex justify-start">
              <div className="max-w-[80%] rounded-lg bg-slate-100 px-3 py-2 text-sm text-slate-800" data-testid="respuesta-ia">
                <EtiquetaSugeridoIa className="mb-1" />
                {m.texto ? <p className="whitespace-pre-wrap">{m.texto}</p> : <Spinner tamano={14} etiqueta="El asistente está escribiendo" />}
              </div>
            </div>
          ),
        )}

        {error && (
          <p role="alert" className="text-center text-sm text-peligro">
            {error}
          </p>
        )}
        <div ref={finRef} />
      </div>

      <form
        className="flex gap-2 border-t border-slate-200 p-3"
        onSubmit={(e) => {
          e.preventDefault()
          handleEnviar(pregunta)
        }}
      >
        <label htmlFor="pregunta-ia" className="sr-only">
          Pregunta para el asistente
        </label>
        <input
          id="pregunta-ia"
          value={pregunta}
          onChange={(e) => setPregunta(e.target.value)}
          placeholder="Escribe tu pregunta…"
          className="flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
        />
        {respondiendo ? (
          <Button variante="secundario" onClick={detener}>
            Detener
          </Button>
        ) : (
          <Button type="submit" disabled={!pregunta.trim()}>
            Enviar
          </Button>
        )}
      </form>
    </section>
  )
}
