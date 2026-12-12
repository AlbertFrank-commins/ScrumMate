import { expect, test } from '@playwright/test'
import {
  abrirProyecto,
  apiAgregarMiembro,
  apiCrearProyecto,
  apiCrearSprint,
  apiUsuarioConToken,
  iniciarSesion,
  irA,
  usuarioNuevo,
} from '../helpers'

test.describe('E2E-06 Permisos', () => {
  test('un Desarrollador no ve el botón de iniciar sprint', async ({ page, request }) => {
    // Escenario: proyecto con un sprint planificado y un Desarrollador como miembro
    const po = usuarioNuevo('po')
    const sm = usuarioNuevo('sm')
    const dev = usuarioNuevo('dev')
    const proyecto = `Permisos E2E ${Date.now()}`

    const tokenPo = await apiUsuarioConToken(request, po)
    const tokenSm = await apiUsuarioConToken(request, sm)
    await apiUsuarioConToken(request, dev)
    const proyectoId = await apiCrearProyecto(request, tokenPo, proyecto)
    await apiAgregarMiembro(request, tokenPo, proyectoId, sm.email, 'ScrumMaster')
    await apiAgregarMiembro(request, tokenPo, proyectoId, dev.email, 'Desarrollador')
    await apiCrearSprint(request, tokenSm, proyectoId, 'Sprint planificado E2E')

    // El Desarrollador entra al proyecto
    await iniciarSesion(page, dev)
    await abrirProyecto(page, proyecto)
    await expect(page.getByText('Desarrollador').first()).toBeVisible()

    // Backlog: no puede crear historias (solo el Product Owner)
    await expect(page.getByRole('button', { name: '+ Nueva historia' })).toHaveCount(0)

    // Sprints: ve el sprint, pero no puede crearlo, planificarlo ni iniciarlo
    await irA(page, 'Sprints')
    const tarjeta = page.getByRole('article', { name: 'Sprint planificado E2E' })
    await expect(tarjeta).toBeVisible()
    await expect(tarjeta.getByRole('button', { name: 'Iniciar' })).toHaveCount(0)
    await expect(tarjeta.getByRole('link', { name: 'Planificar' })).toHaveCount(0)
    await expect(page.getByRole('button', { name: '+ Nuevo sprint' })).toHaveCount(0)

    // Tampoco ve la configuración del proyecto (gestión de miembros)
    await expect(page.getByRole('link', { name: 'Configuración' })).toHaveCount(0)
  })
})
