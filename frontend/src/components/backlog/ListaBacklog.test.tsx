import { render } from '@testing-library/react'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { MemoryRouter } from 'react-router-dom'
import * as dndKit from '@dnd-kit/core'
import type { Historia } from '../../api/tipos'
import { useProyectoStore } from '../../store/proyectoStore'
import ListaBacklog from './ListaBacklog'

vi.mock('@dnd-kit/core', async (importOriginal) => {
  const original = await importOriginal<typeof import('@dnd-kit/core')>()
  return { ...original, useSensor: vi.fn(original.useSensor) }
})

const historia: Historia = {
  id: 'h-0001',
  titulo: 'Iniciar sesión',
  prioridad: 'Alta',
  puntos: 3,
  estado: 'PorHacer',
  ordenBacklog: 1,
}

describe('ListaBacklog', () => {
  beforeEach(() => {
    useProyectoStore.setState({ rolActual: 'ProductOwner' })
    vi.mocked(dndKit.useSensor).mockClear()
  })

  // #27: sin distancia mínima, el clic del mouse empezaba un arrastre y no abría el detalle.
  // jsdom no simula eventos de puntero reales; el comportamiento en el navegador lo prueba E2E-02.
  it('el arrastre con el mouse empieza recién al mover 5 px, así un clic abre la historia', () => {
    render(
      <MemoryRouter>
        <ListaBacklog historias={[historia]} onReordenar={() => {}} />
      </MemoryRouter>,
    )

    expect(dndKit.useSensor).toHaveBeenCalledWith(dndKit.PointerSensor, { activationConstraint: { distance: 5 } })
  })
})
