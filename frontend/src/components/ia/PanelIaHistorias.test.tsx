import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import { beforeEach, describe, expect, it } from 'vitest'
import * as historiasApi from '../../api/historias'
import { resetBacklogData } from '../../mocks/handlers'
import { server } from '../../mocks/server'
import PanelIaHistorias from './PanelIaHistorias'

function renderPanel() {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <PanelIaHistorias proyectoId="1" />
    </QueryClientProvider>,
  )
}

async function generar(idea = 'clientes') {
  fireEvent.change(screen.getByLabelText('Idea para generar historias'), { target: { value: idea } })
  fireEvent.click(screen.getByRole('button', { name: 'Generar historias' }))
  return screen.findByRole('list', { name: 'Historias sugeridas' })
}

describe('PanelIaHistorias', () => {
  beforeEach(() => resetBacklogData())

  it('muestra las sugerencias con la etiqueta Sugerido por IA', async () => {
    renderPanel()
    const lista = await generar()
    expect(within(lista).getAllByRole('listitem')).toHaveLength(3)
    expect(within(lista).getAllByText('Sugerido por IA')).toHaveLength(3)
    expect(within(lista).getByText('Registrar clientes')).toBeInTheDocument()
  })

  it('no guarda nada hasta pulsar Aceptar (RN-10)', async () => {
    renderPanel()
    const antes = (await historiasApi.listarBacklog('1')).length
    await generar()
    expect(await historiasApi.listarBacklog('1')).toHaveLength(antes)

    fireEvent.click(screen.getByRole('button', { name: 'Aceptar (3)' }))
    await waitFor(() => expect(screen.queryByRole('list', { name: 'Historias sugeridas' })).not.toBeInTheDocument())
    expect(await historiasApi.listarBacklog('1')).toHaveLength(antes + 3)
  })

  it('envía solo las historias no descartadas y con las ediciones', async () => {
    let enviado: unknown
    server.use(
      http.post('/api/v1/ia/sugerencias/:id/aceptar', async ({ request }) => {
        enviado = await request.json()
        return new HttpResponse(null, { status: 204 })
      }),
    )
    renderPanel()
    await generar()
    fireEvent.click(screen.getByRole('button', { name: 'Descartar Exportar clientes' }))
    fireEvent.click(screen.getByRole('button', { name: 'Editar Listar clientes' }))
    fireEvent.change(screen.getByLabelText('Título'), { target: { value: 'Buscar clientes' } })
    fireEvent.click(screen.getByRole('button', { name: 'Listo Buscar clientes' }))
    fireEvent.click(screen.getByRole('button', { name: 'Aceptar (2)' }))

    await waitFor(() => expect(enviado).toBeDefined())
    const { historias } = JSON.parse((enviado as { salidaEditadaJson: string }).salidaEditadaJson) as {
      historias: { titulo: string }[]
    }
    expect(historias.map((h) => h.titulo)).toEqual(['Registrar clientes', 'Buscar clientes'])
  })

  it('descartar todas limpia la lista sin llamar a la API', async () => {
    renderPanel()
    const antes = (await historiasApi.listarBacklog('1')).length
    await generar()
    fireEvent.click(screen.getByRole('button', { name: 'Descartar todas' }))
    expect(screen.queryByRole('list', { name: 'Historias sugeridas' })).not.toBeInTheDocument()
    expect(await historiasApi.listarBacklog('1')).toHaveLength(antes)
  })
})
