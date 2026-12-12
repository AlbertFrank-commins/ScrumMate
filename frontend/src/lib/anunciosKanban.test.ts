import type { Active, Over } from '@dnd-kit/core'
import type { Historia, Tablero } from '../api/tipos'
import { crearAnunciosKanban } from './anunciosKanban'

const tablero = {
  sprintId: 's-1',
  columnas: [
    {
      estado: 'EnProgreso',
      puntos: 5,
      historias: [{ id: 'h-9', titulo: 'Generar historias con IA' } as Historia],
    },
  ],
} as Tablero

const active = { id: 'h-9' } as Active
const sobre = (id: string) => ({ id }) as Over

describe('crearAnunciosKanban', () => {
  const anuncios = crearAnunciosKanban(tablero)

  it('anuncia en español con el título de la historia y el nombre de la columna', () => {
    expect(anuncios.onDragStart({ active })).toBe('Tomaste la historia «Generar historias con IA».')
    expect(anuncios.onDragEnd({ active, over: sobre('Hecho') })).toBe(
      'Soltaste la historia «Generar historias con IA» en la columna Hecho.',
    )
  })

  it('no muestra el id interno ni textos en inglés', () => {
    const texto = anuncios.onDragOver?.({
      active,
      over: sobre('EnRevision'),
    })
    expect(texto).toBe('La historia «Generar historias con IA» está sobre la columna En revisión.')
    expect(texto).not.toMatch(/h-9|Draggable|droppable/)
  })

  it('avisa cuando se suelta fuera de una columna o se cancela', () => {
    expect(anuncios.onDragEnd({ active, over: null })).toMatch(/no se movió/)
    expect(anuncios.onDragCancel({ active, over: null })).toBe(
      'Cancelaste el movimiento de la historia «Generar historias con IA».',
    )
  })
})
