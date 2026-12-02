import { useResumirSprint } from '../../hooks/useIa'
import Button from '../ui/Button'
import EtiquetaSugeridoIa from './EtiquetaSugeridoIa'

interface ResumenSprintIaProps {
  sprintId: string
}

function Lista({ titulo, elementos, vacio }: { titulo: string; elementos: string[]; vacio: string }) {
  return (
    <div>
      <h4 className="text-xs font-semibold uppercase tracking-wide text-slate-500">{titulo}</h4>
      {elementos.length === 0 ? (
        <p className="mt-1 text-sm text-slate-500">{vacio}</p>
      ) : (
        <ul className="mt-1 list-disc space-y-1 pl-5 text-sm text-slate-700">
          {elementos.map((e, i) => (
            <li key={i}>{e}</li>
          ))}
        </ul>
      )}
    </div>
  )
}

/**
 * Tarjeta con avance, bloqueos, riesgos y recomendación del sprint.
 * Es solo informativa: no guarda nada.
 * Responsable: Eliana (Módulo B).
 */
export default function ResumenSprintIa({ sprintId }: ResumenSprintIaProps) {
  const resumir = useResumirSprint(sprintId)
  const resumen = resumir.data

  return (
    <section aria-labelledby="titulo-resumen-ia" className="rounded-tarjeta border border-purple-200 bg-white p-5 shadow-sm">
      <div className="flex items-center justify-between gap-3">
        <h3 id="titulo-resumen-ia" className="font-semibold text-slate-800">
          Resumen del sprint
        </h3>
        <Button variante={resumen ? 'secundario' : 'primario'} onClick={() => resumir.mutate()} cargando={resumir.isPending}>
          {resumen ? 'Regenerar' : 'Generar resumen'}
        </Button>
      </div>

      {!resumen && !resumir.isPending && (
        <p className="mt-2 text-sm text-slate-500">Pide a la IA un resumen del avance, bloqueos y riesgos del sprint.</p>
      )}
      {resumir.isError && !resumen && (
        <p role="alert" className="mt-2 text-sm text-peligro">
          No se pudo generar el resumen. Intenta de nuevo.
        </p>
      )}

      {resumen && (
        <div className="mt-4 space-y-4" aria-live="polite">
          <EtiquetaSugeridoIa />
          <div>
            <h4 className="text-xs font-semibold uppercase tracking-wide text-slate-500">Avance</h4>
            <p className="mt-1 text-sm text-slate-700">{resumen.avance}</p>
          </div>
          <div className="grid gap-4 md:grid-cols-2">
            <Lista titulo="Bloqueos" elementos={resumen.bloqueos} vacio="Sin bloqueos." />
            <Lista titulo="Riesgos" elementos={resumen.riesgos} vacio="Sin riesgos." />
          </div>
          <div className="rounded-lg bg-primario-suave p-3">
            <h4 className="text-xs font-semibold uppercase tracking-wide text-primario-oscuro">Recomendación</h4>
            <p className="mt-1 text-sm text-slate-800">{resumen.recomendacion}</p>
          </div>
        </div>
      )}
    </section>
  )
}
