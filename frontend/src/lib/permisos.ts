import type { RolProyecto } from '../api/tipos'

export type Accion =
  | 'crearHistoria'
  | 'agregarCriterio'
  | 'priorizarBacklog'
  | 'gestionarSprint'
  | 'gestionarMiembros'
  | 'moverTarjeta'
  | 'generarHistoriasIa'
  | 'generarCriteriosIa'
  | 'sugerirEstimacionIa'

const PERMISOS_POR_ROL: Record<RolProyecto, ReadonlySet<Accion>> = {
  ProductOwner: new Set<Accion>([
    'crearHistoria',
    'agregarCriterio',
    'priorizarBacklog',
    'gestionarMiembros',
    'generarHistoriasIa',
    'generarCriteriosIa',
    'sugerirEstimacionIa',
    'moverTarjeta',
  ]),
  ScrumMaster: new Set<Accion>(['gestionarSprint', 'moverTarjeta', 'sugerirEstimacionIa']),
  Desarrollador: new Set<Accion>(['moverTarjeta', 'sugerirEstimacionIa']),
}

/**
 * Solo decide si se muestra un botón. La regla real la valida la API (RN-02, RN-03).
 */
export function puede(rol: RolProyecto | null, accion: Accion): boolean {
  if (!rol) return false
  return PERMISOS_POR_ROL[rol].has(accion)
}
