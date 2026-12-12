import { expect, test } from '@playwright/test'
import {
  abrirProyecto,
  apiAgregarAlSprint,
  apiAgregarMiembro,
  apiCrearHistoria,
  apiCrearProyecto,
  apiCrearSprint,
  apiIniciarSprint,
  apiUsuarioConToken,
  iniciarSesion,
  irA,
  usuarioNuevo,
} from '../helpers'

test.describe('E2E-04 Regla de negocio', () => {
  test('intentar iniciar un segundo sprint activo muestra el error RN-01', async ({ page, request }) => {
    // Escenario: un sprint ya activo y otro planificado en el mismo proyecto
    const po = usuarioNuevo('po')
    const sm = usuarioNuevo('sm')
    const proyecto = `Reglas E2E ${Date.now()}`

    const tokenPo = await apiUsuarioConToken(request, po)
    const tokenSm = await apiUsuarioConToken(request, sm)
    const proyectoId = await apiCrearProyecto(request, tokenPo, proyecto)
    await apiAgregarMiembro(request, tokenPo, proyectoId, sm.email, 'ScrumMaster')

    const activo = await apiCrearSprint(request, tokenSm, proyectoId, 'Sprint activo E2E')
    const historia = await apiCrearHistoria(request, tokenPo, proyectoId, 'Historia del sprint activo', 3)
    await apiAgregarAlSprint(request, tokenSm, activo, historia)
    await apiIniciarSprint(request, tokenSm, activo)
    await apiCrearSprint(request, tokenSm, proyectoId, 'Sprint siguiente E2E')

    // El Scrum Master intenta iniciar el segundo sprint desde la pantalla
    await iniciarSesion(page, sm)
    await abrirProyecto(page, proyecto)
    await irA(page, 'Sprints')
    const siguiente = page.getByRole('article', { name: 'Sprint siguiente E2E' })
    await siguiente.getByRole('button', { name: 'Iniciar' }).click()

    // La API lo rechaza (RN-01) y la pantalla muestra el motivo
    await expect(page.getByRole('alert').filter({ hasText: 'ya tiene un sprint activo' })).toBeVisible()
    await expect(siguiente).toContainText('Planificado')
    await expect(page.getByRole('article', { name: 'Sprint activo E2E' })).toContainText('Activo')
  })
})
