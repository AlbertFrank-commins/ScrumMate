import { CartesianGrid, Legend, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import type { Burndown } from '../../api/tipos'
import { formatearFechaCorta, formatearPuntos } from '../../lib/formato'

interface GraficoBurndownProps {
  datos: Burndown
}

/**
 * Línea real contra línea ideal (Recharts).
 * Incluye una tabla oculta con los mismos datos para lectores de pantalla.
 * Responsable: Eliana (Módulo B).
 */
export default function GraficoBurndown({ datos }: GraficoBurndownProps) {
  const filas = datos.puntos.map((p) => ({ ...p, etiqueta: formatearFechaCorta(p.fecha) }))

  if (filas.length === 0) {
    return <p className="py-10 text-center text-sm text-slate-500">El sprint todavía no tiene datos de avance.</p>
  }

  return (
    <figure>
      <div className="h-72" aria-hidden="true">
        <ResponsiveContainer width="100%" height="100%">
          <LineChart data={filas} margin={{ top: 8, right: 16, bottom: 0, left: -16 }}>
            <CartesianGrid strokeDasharray="3 3" stroke="#E2E8F0" />
            <XAxis dataKey="etiqueta" tick={{ fontSize: 12, fill: '#64748B' }} />
            <YAxis allowDecimals={false} tick={{ fontSize: 12, fill: '#64748B' }} />
            <Tooltip formatter={(valor) => (typeof valor === 'number' ? formatearPuntos(valor) : valor)} />
            <Legend wrapperStyle={{ fontSize: 12 }} />
            <Line type="linear" dataKey="puntosIdeales" name="Ideal" stroke="#94A3B8" strokeDasharray="6 4" dot={false} />
            <Line type="monotone" dataKey="puntosRestantes" name="Real" stroke="#4F46E5" strokeWidth={2} dot={{ r: 3 }} connectNulls={false} />
          </LineChart>
        </ResponsiveContainer>
      </div>
      <table className="sr-only">
        <caption>Burndown: puntos restantes por día</caption>
        <thead>
          <tr>
            <th scope="col">Fecha</th>
            <th scope="col">Ideal</th>
            <th scope="col">Real</th>
          </tr>
        </thead>
        <tbody>
          {filas.map((f) => (
            <tr key={f.fecha}>
              <td>{f.etiqueta}</td>
              <td>{formatearPuntos(f.puntosIdeales)}</td>
              <td>{f.puntosRestantes == null ? '—' : formatearPuntos(f.puntosRestantes)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </figure>
  )
}
