import { expect, test } from '@playwright/test'
import {
  abrirProyecto,
  apiAgregarMiembro,
  apiCrearHistoria,
  apiCrearProyecto,
  apiUsuarioConToken,
  arrastrar,
  columnaKanban,
  fecha,
  iniciarSesion,
  irA,
  usuarioNuevo,
} from '../helpers'

// Pantalla ancha para que las 4 columnas del Kanban quepan sin desplazamiento
test.use({ viewport: { width: 1600, height: 1000 } })

test.describe('E2E-03 Ciclo de sprint', () => {
  test('crea sprint, agrega historias, inicia, mueve en Kanban hasta Hecho y cierra', async ({ page, request }) => {
    // Escenario: un Product Owner con 2 historias estimadas y un Scrum Master en el proyecto
    const po = usuarioNuevo('po')
    const sm = usuarioNuevo('sm')
    const proyecto = `Sprint E2E ${Date.now()}`
    const sprint = 'Sprint E2E 1'
    const terminada = 'Como usuario quiero iniciar sesión'
    const pendiente = 'Como usuario quiero recuperar mi clave'

    const tokenPo = await apiUsuarioConToken(request, po)
    await apiUsuarioConToken(request, sm)
    const proyectoId = await apiCrearProyecto(request, tokenPo, proyecto)
    await apiAgregarMiembro(request, tokenPo, proyectoId, sm.email, 'ScrumMaster')
    await apiCrearHistoria(request, tokenPo, proyectoId, terminada, 3)
    await apiCrearHistoria(request, tokenPo, proyectoId, pendiente, 5)

    // 1. El Scrum Master crea el sprint
    await iniciarSesion(page, sm)
    await abrirProyecto(page, proyecto)
    await irA(page, 'Sprints')
    await page.getByRole('button', { name: '+ Nuevo sprint' }).click()
    const modal = page.getByRole('dialog', { name: 'Nuevo sprint' })
    await modal.getByLabel('Nombre').fill(sprint)
    await modal.getByLabel('Fecha de inicio').fill(fecha(0))
    await modal.getByLabel('Fecha de fin').fill(fecha(13))
    await modal.getByRole('button', { name: 'Crear sprint' }).click()
    await expect(modal).toBeHidden()

    // 2. Planifica: agrega las 2 historias estimadas (8 puntos comprometidos)
    const tarjeta = page.getByRole('article', { name: sprint })
    await tarjeta.getByRole('link', { name: 'Planificar' }).click()
    await expect(page.getByRole('heading', { name: `Planificar ${sprint}` })).toBeVisible()
    await page.getByRole('button', { name: `Agregar ${terminada}` }).click()
    await expect(page.getByRole('button', { name: `Quitar ${terminada}` })).toBeVisible()
    await page.getByRole('button', { name: `Agregar ${pendiente}` }).click()
    await expect(page.getByRole('button', { name: `Quitar ${pendiente}` })).toBeVisible()
    await expect(page.getByText('Puntos comprometidos:')).toContainText('8')

    // 3. Inicia el sprint
    await page.getByRole('link', { name: '← Sprints' }).click()
    await tarjeta.getByRole('button', { name: 'Iniciar' }).click()
    await expect(page.getByRole('status').filter({ hasText: 'Sprint iniciado' })).toBeVisible()

    // 4. Mueve una historia por el Kanban hasta Hecho (RN-07: pasa por En revisión)
    await tarjeta.getByRole('link', { name: 'Ver tablero' }).click()
    await expect(page.getByRole('heading', { name: `Tablero · ${sprint}` })).toBeVisible()
    const historia = page.getByRole('button', { name: `Ver detalle de historia: ${terminada}` })
    for (const estado of ['EnProgreso', 'EnRevision', 'Hecho'] as const) {
      await arrastrar(page, historia, columnaKanban(page, estado))
      await expect(columnaKanban(page, estado).getByRole('button', { name: `Ver detalle de historia: ${terminada}` })).toBeVisible()
    }
    await expect(page.getByText('3 de 8 puntos completados')).toBeVisible()

    // 5. Cierra el sprint: la historia pendiente vuelve al backlog
    await page.getByRole('button', { name: 'Cerrar sprint' }).click()
    const confirmar = page.getByRole('dialog', { name: `Cerrar ${sprint}` })
    await confirmar.getByRole('button', { name: 'Cerrar sprint' }).click()
    await expect(page.getByRole('status').filter({ hasText: 'Sprint cerrado' })).toBeVisible()

    await irA(page, 'Sprints')
    await expect(page.getByRole('heading', { name: 'Cerrados' })).toBeVisible()
    await expect(page.getByRole('article', { name: sprint })).toContainText('Cerrado')
  })
})
