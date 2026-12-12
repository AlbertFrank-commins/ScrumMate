/** "2026-11-18" → "18 nov" */
export function formatearFechaCorta(fechaIso: string): string {
  if (!fechaIso) return ''
  const fecha = new Date(fechaIso)
  if (Number.isNaN(fecha.getTime())) return ''

  return new Intl.DateTimeFormat('es', {
    day: 'numeric',
    month: 'short',
    timeZone: 'UTC',
  })
    .format(fecha)
    .replace(/\.$/, '')
}

/** "Albert García" → "AG" */
export function iniciales(nombre: string): string {
  const partes = nombre.trim().split(/\s+/).filter(Boolean)
  if (partes.length === 0) return ''
  return partes
    .slice(0, 2)
    .map((parte) => parte[0])
    .join('')
    .toUpperCase()
}

/** 19.384 → "19,4" (formato en español, como mucho un decimal). */
export function formatearPuntos(puntos: number): string {
  return new Intl.NumberFormat('es', { maximumFractionDigits: 1 }).format(puntos)
}

/** (1, 'historia', 'historias') → "1 historia"; (3, …) → "3 historias". */
export function pluralizar(cantidad: number, singular: string, plural: string): string {
  return `${cantidad} ${cantidad === 1 ? singular : plural}`
}
