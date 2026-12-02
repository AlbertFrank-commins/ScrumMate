import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import type { ReactNode } from 'react'
import { beforeEach, describe, expect, it } from 'vitest'
import * as historiasApi from '../../api/historias'
import { resetBacklogData } from '../../mocks/handlers'
import { server } from '../../mocks/server'
import BotonSugerirIa from './BotonSugerirIa'
import ChatAsistente from './ChatAsistente'
import ResumenSprintIa from './ResumenSprintIa'

function conQuery(ui: ReactNode) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  return render(<QueryClientProvider client={qc}>{ui}</QueryClientProvider>)
}

beforeEach(() => resetBacklogData())

describe('BotonSugerirIa', () => {
  it('muestra la estimación sugerida y la guarda solo al aceptar', async () => {
    conQuery(<BotonSugerirIa tipo="estimacion" historiaId="h-2" />)
    fireEvent.click(screen.getByRole('button', { name: /Sugerir estimación/ }))

    expect(await screen.findByText('5 puntos')).toBeInTheDocument()
    expect(screen.getByText('Sugerido por IA')).toBeInTheDocument()
    expect((await historiasApi.obtener('h-2')).historia.puntos).toBeUndefined()

    fireEvent.click(screen.getByRole('button', { name: 'Aceptar' }))
    await waitFor(() => expect(screen.queryByText('5 puntos')).not.toBeInTheDocument())
    expect((await historiasApi.obtener('h-2')).historia.puntos).toBe(5)
  })

  it('descarta los criterios sugeridos sin guardarlos', async () => {
    conQuery(<BotonSugerirIa tipo="criterios" historiaId="h-1" />)
    fireEvent.click(screen.getByRole('button', { name: /Sugerir criterios/ }))
    expect(await screen.findByText(/completo el formulario/)).toBeInTheDocument()

    fireEvent.click(screen.getByRole('button', { name: 'Descartar' }))
    await waitFor(() => expect(screen.queryByText(/completo el formulario/)).not.toBeInTheDocument())
    expect((await historiasApi.obtener('h-1')).criterios).toHaveLength(1)
  })
})

describe('ResumenSprintIa', () => {
  it('genera el resumen con bloqueos y permite regenerar', async () => {
    conQuery(<ResumenSprintIa sprintId="s-1" />)
    fireEvent.click(screen.getByRole('button', { name: 'Generar resumen' }))

    expect(await screen.findByText('0 de 2 historias terminadas.')).toBeInTheDocument()
    expect(screen.getByText('"Registrar usuario" espera revisión.')).toBeInTheDocument()
    expect(screen.getByText('Sugerido por IA')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Regenerar' })).toBeInTheDocument()
  })
})

describe('ChatAsistente', () => {
  it('pinta la respuesta que llega por streaming', async () => {
    conQuery(<ChatAsistente proyectoId="1" />)
    fireEvent.click(screen.getByRole('button', { name: '¿Cómo va el sprint activo?' }))

    expect(await screen.findByText('¿Cómo va el sprint activo?')).toBeInTheDocument()
    await waitFor(() =>
      expect(screen.getByTestId('respuesta-ia')).toHaveTextContent(
        'El sprint activo tiene 7 puntos comprometidos y 1 historia en revisión.',
      ),
    )
    expect(screen.getByRole('button', { name: 'Enviar' })).toBeInTheDocument()
  })

  it('muestra el error si la API falla', async () => {
    server.use(
      http.post('/api/v1/proyectos/:id/ia/chat', () =>
        HttpResponse.json({ title: 'El modelo no respondió a tiempo', status: 503 }, { status: 503 }),
      ),
    )
    conQuery(<ChatAsistente proyectoId="1" />)
    fireEvent.change(screen.getByLabelText('Pregunta para el asistente'), { target: { value: 'Hola' } })
    fireEvent.click(screen.getByRole('button', { name: 'Enviar' }))
    expect(await screen.findByRole('alert')).toHaveTextContent('El modelo no respondió a tiempo')
  })
})
