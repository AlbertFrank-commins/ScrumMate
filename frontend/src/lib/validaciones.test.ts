import { describe, expect, it } from 'vitest'
import { esquemaSprint } from './validaciones'

const valido = { nombre: 'Sprint 3', meta: '', fechaInicio: '2026-12-07', fechaFin: '2026-12-14' }

describe('esquemaSprint (RN-08)', () => {
  it('acepta un sprint de 1 a 4 semanas', () => {
    expect(esquemaSprint.safeParse(valido).success).toBe(true)
    expect(esquemaSprint.safeParse({ ...valido, fechaFin: '2027-01-04' }).success).toBe(true)
  })

  it('rechaza fin anterior o igual al inicio', () => {
    const r = esquemaSprint.safeParse({ ...valido, fechaFin: '2026-12-07' })
    expect(r.success).toBe(false)
    expect(r.error?.issues[0].message).toMatch(/posterior/)
  })

  it('rechaza sprints de menos de 1 semana o más de 4', () => {
    expect(esquemaSprint.safeParse({ ...valido, fechaFin: '2026-12-10' }).success).toBe(false)
    expect(esquemaSprint.safeParse({ ...valido, fechaFin: '2027-01-05' }).success).toBe(false)
  })

  it('exige nombre', () => {
    expect(esquemaSprint.safeParse({ ...valido, nombre: '   ' }).success).toBe(false)
  })
})
