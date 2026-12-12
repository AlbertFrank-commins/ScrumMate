import { formatearFechaCorta, iniciales, formatearPuntos, pluralizar } from './formato'

describe('formatearFechaCorta', () => {
  it('formatea una fecha ISO en formato corto en español', () => {
    expect(formatearFechaCorta('2026-11-18')).toBe('18 nov')
    expect(formatearFechaCorta('2026-01-05T14:30:00Z')).toBe('5 ene')
  })

  it('devuelve cadena vacía ante entradas vacías o inválidas', () => {
    expect(formatearFechaCorta('')).toBe('')
    expect(formatearFechaCorta('fecha-invalida')).toBe('')
  })
})

describe('iniciales', () => {
  it('obtiene las dos iniciales en mayúscula de un nombre completo', () => {
    expect(iniciales('Albert García')).toBe('AG')
    expect(iniciales('  eliana   montero  ')).toBe('EM')
  })

  it('maneja nombres de una palabra o vacíos', () => {
    expect(iniciales('Ezequiel')).toBe('E')
    expect(iniciales('   ')).toBe('')
  })
})

describe('formatearPuntos', () => {
  it('usa coma decimal y como mucho un decimal', () => {
    expect(formatearPuntos(19.384)).toBe('19,4')
    expect(formatearPuntos(21)).toBe('21')
    expect(formatearPuntos(0)).toBe('0')
  })
})

describe('pluralizar', () => {
  it('usa el singular solo para 1', () => {
    expect(pluralizar(1, 'historia', 'historias')).toBe('1 historia')
    expect(pluralizar(0, 'historia', 'historias')).toBe('0 historias')
    expect(pluralizar(3, 'sprint cerrado', 'sprints cerrados')).toBe('3 sprints cerrados')
  })
})
