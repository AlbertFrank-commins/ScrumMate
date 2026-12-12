import { expect, test } from '@playwright/test'
import { crearYAbrirProyecto, iniciarSesion, registrar, usuarioNuevo } from '../helpers'

test.describe('E2E-02 Proyecto y backlog', () => {
  test('crea un proyecto, agrega 3 historias y las estima con 3, 5 y 8', async ({ page }) => {
    const usuario = usuarioNuevo('backlog')
    const proyecto = `Proyecto E2E ${Date.now()}`
    const historias = [
      { titulo: 'Como usuario quiero registrarme', puntos: '3' },
      { titulo: 'Como usuario quiero crear un proyecto', puntos: '5' },
      { titulo: 'Como Product Owner quiero priorizar el backlog', puntos: '8' },
    ]

    await registrar(page, usuario)
    await iniciarSesion(page, usuario)

    // 1. El creador del proyecto queda como Product Owner
    await crearYAbrirProyecto(page, proyecto)
    await expect(page.getByText('Product Owner').first()).toBeVisible()

    // 2. Crear las 3 historias desde el modal "Nueva historia de usuario"
    for (const historia of historias) {
      await page.getByRole('button', { name: '+ Nueva historia' }).click()
      const modal = page.getByRole('dialog', { name: 'Nueva historia de usuario' })
      await modal.getByLabel('Título').fill(historia.titulo)
      await modal.getByRole('button', { name: 'Guardar historia' }).click()
      await expect(modal).toBeHidden()
      await expect(page.getByLabel(`Ver detalle de historia: ${historia.titulo}`, { exact: true })).toBeVisible()
    }

    // 3. Estimar cada historia desde su detalle (botones Fibonacci, RN-04)
    for (const historia of historias) {
      // Se abre con Enter: en el backlog un clic del mouse inicia el arrastre (PointerSensor sin
      // distancia mínima) y no navega. Defecto registrado para el Módulo B (ver docs/12-log-pruebas.md).
      const fila = page.getByLabel(`Ver detalle de historia: ${historia.titulo}`, { exact: true })
      await fila.focus()
      await page.keyboard.press('Enter')
      await expect(page.getByRole('heading', { name: historia.titulo })).toBeVisible()

      const selector = page.getByRole('group', { name: 'Puntos de historia' })
      await selector.getByRole('button', { name: historia.puntos, exact: true }).click()
      await expect(selector.getByRole('button', { name: historia.puntos, exact: true })).toHaveAttribute(
        'aria-pressed',
        'true',
      )

      await page.getByRole('link', { name: 'Backlog' }).click()
      await expect(page).toHaveURL(/\/backlog$/)
    }

    // 4. En el backlog cada historia muestra sus puntos
    for (const historia of historias) {
      await expect(page.getByLabel(`Ver detalle de historia: ${historia.titulo}`, { exact: true })).toContainText(historia.puntos)
    }
  })
})
