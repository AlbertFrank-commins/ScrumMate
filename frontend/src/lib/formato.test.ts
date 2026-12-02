import { formatearFechaCorta, iniciales } from './formato'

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
