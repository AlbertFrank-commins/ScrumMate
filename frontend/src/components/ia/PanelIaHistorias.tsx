import { useState } from 'react'
import type { HistoriaSugerida, Prioridad } from '../../api/tipos'
import { useAceptarSugerencia, useGenerarHistorias } from '../../hooks/useIa'
import { ETIQUETA_PRIORIDAD } from '../../lib/constantes'
import { pluralizar } from '../../lib/formato'
import { useToastStore } from '../../store/toastStore'
import Button from '../ui/Button'
import EtiquetaSugeridoIa from './EtiquetaSugeridoIa'

interface PanelIaHistoriasProps {
  proyectoId: string
}

interface ItemSugerido extends HistoriaSugerida {
  clave: number
}

const PRIORIDADES: Prioridad[] = ['Baja', 'Media', 'Alta', 'Critica']

function TarjetaSugerida({
  item,
  onCambiar,
  onDescartar,
}: {
  item: ItemSugerido
  onCambiar: (item: ItemSugerido) => void
  onDescartar: () => void
}) {
  const [editando, setEditando] = useState(false)

  return (
    <li className="rounded-lg border border-purple-200 bg-white p-3 shadow-sm">
      <EtiquetaSugeridoIa />
      {editando ? (
        <div className="mt-2 space-y-2">
          <label className="block text-xs font-medium text-slate-600">
            Título
            <input
              value={item.titulo}
              onChange={(e) => onCambiar({ ...item, titulo: e.target.value })}
              className="mt-1 w-full rounded-lg border border-slate-300 px-2 py-1 text-sm focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
            />
          </label>
          <label className="block text-xs font-medium text-slate-600">
            Prioridad
            <select
              value={item.prioridad}
              onChange={(e) => onCambiar({ ...item, prioridad: e.target.value as Prioridad })}
              className="mt-1 w-full rounded-lg border border-slate-300 px-2 py-1 text-sm"
            >
              {PRIORIDADES.map((p) => (
                <option key={p} value={p}>
                  {ETIQUETA_PRIORIDAD[p]}
                </option>
              ))}
            </select>
          </label>
        </div>
      ) : (
        <>
          <p className="mt-2 text-sm font-semibold text-slate-800">{item.titulo}</p>
          <p className="mt-1 text-xs text-slate-600">
            Como {item.comoUn}, quiero {item.quiero}, para {item.para}.
          </p>
          <p className="mt-1 text-xs text-slate-500">Prioridad: {ETIQUETA_PRIORIDAD[item.prioridad]}</p>
        </>
      )}
      <div className="mt-2 flex justify-end gap-1">
        <Button
          variante="texto"
          className="px-2 py-1 text-xs"
          onClick={() => setEditando((e) => !e)}
          disabled={editando && !item.titulo.trim()}
          aria-label={`${editando ? 'Listo' : 'Editar'} ${item.titulo}`}
        >
          {editando ? 'Listo' : 'Editar'}
        </Button>
        <Button variante="texto" className="px-2 py-1 text-xs text-peligro" onClick={onDescartar} aria-label={`Descartar ${item.titulo}`}>
          Descartar
        </Button>
      </div>
    </li>
  )
}

/**
 * Panel lateral: idea → Generar historias → sugerencias con Aceptar / Editar / Descartar.
 * Nada se guarda en el backlog hasta pulsar Aceptar (RN-10).
 * Responsable: Eliana (Módulo B).
 */
export default function PanelIaHistorias({ proyectoId }: PanelIaHistoriasProps) {
  const generar = useGenerarHistorias(proyectoId)
  const aceptar = useAceptarSugerencia()
  const mostrarToast = useToastStore((s) => s.mostrarToast)
  const [idea, setIdea] = useState('')
  const [sugerenciaId, setSugerenciaId] = useState<string | null>(null)
  const [items, setItems] = useState<ItemSugerido[]>([])

  async function handleGenerar(e: React.FormEvent) {
    e.preventDefault()
    if (!idea.trim()) return
    try {
      const r = await generar.mutateAsync(idea.trim())
      setSugerenciaId(r.sugerenciaId)
      setItems(r.historias.map((h, i) => ({ ...h, clave: i })))
    } catch {
      // El interceptor ya mostró el error.
    }
  }

  function limpiar() {
    setSugerenciaId(null)
    setItems([])
  }

  async function handleAceptar() {
    if (!sugerenciaId || items.length === 0) return
    const historias = items.map(({ clave: _clave, ...h }) => ({ ...h, titulo: h.titulo.trim() }))
    try {
      await aceptar.mutateAsync({ sugerenciaId, salidaEditadaJson: JSON.stringify({ historias }) })
      mostrarToast(
        `${pluralizar(historias.length, 'historia agregada', 'historias agregadas')} al backlog`,
        'exito',
      )
      limpiar()
      setIdea('')
    } catch {
      // El interceptor ya mostró el error.
    }
  }

  const hayInvalidas = items.some((i) => !i.titulo.trim())

  return (
    <section aria-labelledby="titulo-panel-ia" className="rounded-tarjeta border border-purple-200 bg-purple-50/50 p-4">
      <h3 id="titulo-panel-ia" className="font-semibold text-slate-800">
        Asistente IA
      </h3>
      <p className="mt-1 text-xs text-slate-500">Describe una idea y la IA propondrá historias de usuario.</p>

      <form onSubmit={(e) => void handleGenerar(e)} className="mt-3 space-y-2">
        <label htmlFor="idea-ia" className="sr-only">
          Idea para generar historias
        </label>
        <textarea
          id="idea-ia"
          rows={3}
          value={idea}
          onChange={(e) => setIdea(e.target.value)}
          placeholder="Ej.: gestión de clientes"
          className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
        />
        <Button type="submit" className="w-full" cargando={generar.isPending} disabled={!idea.trim()}>
          Generar historias
        </Button>
      </form>

      {generar.isPending && (
        <p className="mt-3 text-xs text-slate-500" aria-live="polite">
          La IA está pensando… puede tardar unos segundos.
        </p>
      )}

      {items.length > 0 && (
        <div className="mt-4 space-y-3">
          <ul className="space-y-2" aria-label="Historias sugeridas">
            {items.map((item) => (
              <TarjetaSugerida
                key={item.clave}
                item={item}
                onCambiar={(nuevo) => setItems((xs) => xs.map((x) => (x.clave === nuevo.clave ? nuevo : x)))}
                onDescartar={() => setItems((xs) => xs.filter((x) => x.clave !== item.clave))}
              />
            ))}
          </ul>
          <div className="flex gap-2">
            <Button variante="secundario" className="flex-1" onClick={limpiar}>
              Descartar todas
            </Button>
            <Button className="flex-1" onClick={() => void handleAceptar()} cargando={aceptar.isPending} disabled={hayInvalidas}>
              Aceptar ({items.length})
            </Button>
          </div>
        </div>
      )}

      {sugerenciaId && items.length === 0 && (
        <p className="mt-4 text-center text-xs text-slate-500">Descartaste todas las sugerencias.</p>
      )}
    </section>
  )
}
