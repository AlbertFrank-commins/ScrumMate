import Badge from '../ui/Badge'

/**
 * Etiqueta morada 'Sugerido por IA'. Marca todo lo que viene de la IA (guía UI/UX).
 * Responsable: Eliana (Módulo B).
 */
export default function EtiquetaSugeridoIa({ className = '' }: { className?: string }) {
  return <Badge texto="Sugerido por IA" color="ia" className={className} />
}
