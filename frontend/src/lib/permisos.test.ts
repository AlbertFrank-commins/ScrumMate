import { puede } from './permisos'

describe('puede', () => {
  it('el Product Owner puede crear historias, priorizar, gestionar miembros y generar historias IA', () => {
    expect(puede('ProductOwner', 'crearHistoria')).toBe(true)
    expect(puede('ProductOwner', 'priorizarBacklog')).toBe(true)
    expect(puede('ProductOwner', 'gestionarMiembros')).toBe(true)
    expect(puede('ProductOwner', 'generarHistoriasIa')).toBe(true)
    expect(puede('ProductOwner', 'gestionarSprint')).toBe(false)
  })

  it('el Scrum Master puede gestionar sprints pero no priorizar backlog ni gestionar miembros', () => {
    expect(puede('ScrumMaster', 'gestionarSprint')).toBe(true)
    expect(puede('ScrumMaster', 'priorizarBacklog')).toBe(false)
    expect(puede('ScrumMaster', 'gestionarMiembros')).toBe(false)
  })

  it('el Desarrollador no puede iniciar sprints ni crear historias', () => {
    expect(puede('Desarrollador', 'gestionarSprint')).toBe(false)
    expect(puede('Desarrollador', 'crearHistoria')).toBe(false)
    expect(puede('Desarrollador', 'priorizarBacklog')).toBe(false)
  })

  it('todos los roles pueden mover tarjetas', () => {
    expect(puede('ProductOwner', 'moverTarjeta')).toBe(true)
    expect(puede('ScrumMaster', 'moverTarjeta')).toBe(true)
    expect(puede('Desarrollador', 'moverTarjeta')).toBe(true)
  })

  it('solo el PO genera criterios con IA; todos los miembros piden estimación', () => {
    expect(puede('ProductOwner', 'generarCriteriosIa')).toBe(true)
    expect(puede('ScrumMaster', 'generarCriteriosIa')).toBe(false)
    expect(puede('Desarrollador', 'generarCriteriosIa')).toBe(false)
    expect(puede('ProductOwner', 'sugerirEstimacionIa')).toBe(true)
    expect(puede('ScrumMaster', 'sugerirEstimacionIa')).toBe(true)
    expect(puede('Desarrollador', 'sugerirEstimacionIa')).toBe(true)
  })

  it('solo el PO agrega criterios (RN-02); marcarlos no depende del rol', () => {
    expect(puede('ProductOwner', 'agregarCriterio')).toBe(true)
    expect(puede('ScrumMaster', 'agregarCriterio')).toBe(false)
    expect(puede('Desarrollador', 'agregarCriterio')).toBe(false)
  })

  it('devuelve false cuando no hay rol activo', () => {
    expect(puede(null, 'moverTarjeta')).toBe(false)
    expect(puede(null, 'crearHistoria')).toBe(false)
  })
})
