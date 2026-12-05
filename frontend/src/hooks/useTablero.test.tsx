import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { act, renderHook, waitFor } from '@testing-library/react'
import type { ReactNode } from 'react'
import { beforeEach, describe, expect, it } from 'vitest'
import type { Tablero } from '../api/tipos'
import { resetBacklogData } from '../mocks/handlers'
import { moverEnTablero, useMoverHistoria, useTablero } from './useTablero'

function crearWrapper() {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  return function Wrapper({ children }: { children: ReactNode }) {
    return <QueryClientProvider client={qc}>{children}</QueryClientProvider>
  }
}

function estadoDe(tablero: Tablero | undefined, historiaId: string) {
  return tablero?.columnas.find((c) => c.historias.some((h) => h.id === historiaId))?.estado
}

describe('moverEnTablero', () => {
  const base: Tablero = {
    sprintId: 's-1',
    columnas: [
      { estado: 'PorHacer', puntos: 3, historias: [{ id: 'a', titulo: 'A', prioridad: 'Baja', estado: 'PorHacer', ordenBacklog: 0, puntos: 3 }] },
      { estado: 'EnProgreso', puntos: 0, historias: [] },
    ],
  }

  it('mueve la historia y recalcula los puntos de las columnas', () => {
    const nuevo = moverEnTablero(base, 'a', 'EnProgreso')
    expect(nuevo.columnas[0]).toMatchObject({ puntos: 0, historias: [] })
    expect(nuevo.columnas[1].puntos).toBe(3)
    expect(nuevo.columnas[1].historias[0]).toMatchObject({ id: 'a', estado: 'EnProgreso' })
    expect(base.columnas[0].historias).toHaveLength(1) // no muta el original
  })

  it('devuelve el mismo tablero si la historia no existe o no cambia de estado', () => {
    expect(moverEnTablero(base, 'x', 'EnProgreso')).toBe(base)
    expect(moverEnTablero(base, 'a', 'PorHacer')).toBe(base)
  })
})

describe('useMoverHistoria', () => {
  beforeEach(() => resetBacklogData())

  function useTableroYMover() {
    return { tablero: useTablero('s-1'), mover: useMoverHistoria('1', 's-1') }
  }

  it('aplica el movimiento cuando la API lo acepta', async () => {
    const { result } = renderHook(useTableroYMover, { wrapper: crearWrapper() })
    await waitFor(() => expect(result.current.tablero.data).toBeDefined())

    act(() => result.current.mover.mutate({ historiaId: 'h-3', estado: 'EnRevision' }))

    await waitFor(() => expect(result.current.mover.isSuccess).toBe(true))
    await waitFor(() => expect(estadoDe(result.current.tablero.data, 'h-3')).toBe('EnRevision'))
  })

  it('revierte el movimiento si la API responde 409 (RN-07)', async () => {
    const { result } = renderHook(useTableroYMover, { wrapper: crearWrapper() })
    await waitFor(() => expect(result.current.tablero.data).toBeDefined())

    // h-3 está En progreso: no puede pasar directo a Hecho.
    act(() => result.current.mover.mutate({ historiaId: 'h-3', estado: 'Hecho' }))

    await waitFor(() => expect(result.current.mover.isError).toBe(true))
    expect(estadoDe(result.current.tablero.data, 'h-3')).toBe('EnProgreso')
  })
})
