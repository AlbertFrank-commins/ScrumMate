import type { CriterioSugerido } from '../../api/tipos'
import { useAceptarSugerencia, useGenerarCriterios, useSugerirEstimacion } from '../../hooks/useIa'
import Button from '../ui/Button'
import EtiquetaSugeridoIa from './EtiquetaSugeridoIa'

interface BotonSugerirIaProps {
  tipo: 'criterios' | 'estimacion'
  historiaId: string
}

function CajaSugerencia({
  children,
  aceptando,
  onAceptar,
  onDescartar,
}: {
  children: React.ReactNode
  aceptando: boolean
  onAceptar: () => void
  onDescartar: () => void
}) {
  return (
    <div className="mt-3 rounded-lg border border-purple-200 bg-purple-50/50 p-3" aria-live="polite">
      <EtiquetaSugeridoIa />
      <div className="mt-2 text-sm text-slate-700">{children}</div>
      <div className="mt-3 flex justify-end gap-2">
        <Button variante="secundario" className="px-3 py-1" onClick={onDescartar}>
          Descartar
        </Button>
        <Button className="px-3 py-1" onClick={onAceptar} cargando={aceptando}>
          Aceptar
        </Button>
      </div>
    </div>
  )
}

/**
 * Botón que pide criterios o estimación a la IA y muestra el resultado marcado
 * como "Sugerido por IA". Solo se guarda al pulsar Aceptar (RN-10).
 * Responsable: Eliana (Módulo B).
 */
export default function BotonSugerirIa({ tipo, historiaId }: BotonSugerirIaProps) {
  const criterios = useGenerarCriterios(historiaId)
  const estimacion = useSugerirEstimacion(historiaId)
  const aceptar = useAceptarSugerencia()
  const pedir =
    tipo === 'criterios'
      ? { solicitar: () => criterios.mutate(), reset: criterios.reset, isPending: criterios.isPending }
      : { solicitar: () => estimacion.mutate(), reset: estimacion.reset, isPending: estimacion.isPending }

  async function handleAceptar(sugerenciaId: string) {
    try {
      await aceptar.mutateAsync({ sugerenciaId })
      pedir.reset()
    } catch {
      // El interceptor ya mostró el error.
    }
  }

  const etiqueta = tipo === 'criterios' ? 'Sugerir criterios con IA' : 'Sugerir estimación con IA'

  return (
    <div>
      <Button variante="texto" className="px-2 py-1 text-sm" onClick={pedir.solicitar} cargando={pedir.isPending}>
        ✨ {etiqueta}
      </Button>

      {tipo === 'criterios' && criterios.data && (
        <CajaSugerencia
          aceptando={aceptar.isPending}
          onAceptar={() => void handleAceptar(criterios.data.sugerenciaId)}
          onDescartar={() => criterios.reset()}
        >
          <ul className="space-y-2">
            {criterios.data.criterios.map((c: CriterioSugerido, i) => (
              <li key={i}>
                <strong>Dado</strong> {c.dado}, <strong>cuando</strong> {c.cuando}, <strong>entonces</strong> {c.entonces}
              </li>
            ))}
          </ul>
        </CajaSugerencia>
      )}

      {tipo === 'estimacion' && estimacion.data && (
        <CajaSugerencia
          aceptando={aceptar.isPending}
          onAceptar={() => void handleAceptar(estimacion.data.sugerenciaId)}
          onDescartar={() => estimacion.reset()}
        >
          <p>
            <strong className="text-lg text-primario">{estimacion.data.puntos} puntos</strong>
          </p>
          <p className="mt-1 text-slate-600">{estimacion.data.justificacion}</p>
        </CajaSugerencia>
      )}
    </div>
  )
}
