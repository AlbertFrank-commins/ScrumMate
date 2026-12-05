import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import type { Velocidad } from '../../api/tipos'

interface GraficoVelocidadProps {
  datos: Velocidad[]
}

/**
 * Barras comprometido vs completado por sprint (Recharts).
 * Incluye una tabla oculta con los mismos datos para lectores de pantalla.
 * Responsable: Eliana (Módulo B).
 */
export default function GraficoVelocidad({ datos }: GraficoVelocidadProps) {
  if (datos.length === 0) {
    return <p className="py-10 text-center text-sm text-slate-500">Aún no hay sprints iniciados para medir la velocidad.</p>
  }

  return (
    <figure>
      <div className="h-72" aria-hidden="true">
        <ResponsiveContainer width="100%" height="100%">
          <BarChart data={datos} margin={{ top: 8, right: 16, bottom: 0, left: -16 }}>
            <CartesianGrid strokeDasharray="3 3" stroke="#E2E8F0" vertical={false} />
            <XAxis dataKey="sprint" tick={{ fontSize: 12, fill: '#64748B' }} />
            <YAxis allowDecimals={false} tick={{ fontSize: 12, fill: '#64748B' }} />
            <Tooltip />
            <Legend wrapperStyle={{ fontSize: 12 }} />
            <Bar dataKey="comprometidos" name="Comprometidos" fill="#C7D2FE" radius={[4, 4, 0, 0]} />
            <Bar dataKey="completados" name="Completados" fill="#4F46E5" radius={[4, 4, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>
      <table className="sr-only">
        <caption>Velocidad: puntos comprometidos y completados por sprint</caption>
        <thead>
          <tr>
            <th scope="col">Sprint</th>
            <th scope="col">Comprometidos</th>
            <th scope="col">Completados</th>
          </tr>
        </thead>
        <tbody>
          {datos.map((v) => (
            <tr key={v.sprintId}>
              <td>{v.sprint}</td>
              <td>{v.comprometidos}</td>
              <td>{v.completados}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </figure>
  )
}
