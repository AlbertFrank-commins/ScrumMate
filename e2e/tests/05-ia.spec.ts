import { expect, test } from '@playwright/test'
import { apiEstadoIa, apiUsuarioConToken, crearYAbrirProyecto, iniciarSesion, usuarioNuevo } from '../helpers'

test.describe('E2E-05 Asistente IA', () => {
  // El modelo corre en CPU: una respuesta puede tardar entre 20 y 90 segundos
  test.setTimeout(240_000)

  test('genera historias desde una idea, acepta una y la ve en el backlog', async ({ page, request }) => {
    const po = usuarioNuevo('ia')
    const token = await apiUsuarioConToken(request, po)

    // Si el modelo no está descargado, la prueba se omite con el motivo en el reporte
    const estado = await apiEstadoIa(request, token)
    test.skip(!estado.disponible, `IA no disponible: ${estado.mensaje}. Ejecuta: docker compose up -d ollama-init`)

    await iniciarSesion(page, po)
    await crearYAbrirProyecto(page, `IA E2E ${Date.now()}`)

    // 1. Pedir historias a partir de una idea (solo el Product Owner ve el panel, RN-02)
    await page.getByLabel('Idea para generar historias').fill('Gestión de clientes de una tienda en línea')
    await page.getByRole('button', { name: 'Generar historias' }).click()

    // 2. Esperar las sugerencias del modelo
    const sugerencias = page.getByRole('list', { name: 'Historias sugeridas' })
    await expect(sugerencias).toBeVisible({ timeout: 180_000 })
    const cantidad = await sugerencias.getByRole('listitem').count()
    expect(cantidad).toBeGreaterThanOrEqual(1)

    // 3. Dejar solo la primera y aceptarla (nada se guarda antes de Aceptar, RN-10)
    const titulo = (await sugerencias.getByRole('listitem').first().locator('p.font-semibold').innerText()).trim()
    while ((await sugerencias.getByRole('listitem').count()) > 1) {
      await sugerencias.getByRole('listitem').last().getByRole('button', { name: /^Descartar / }).click()
    }
    await page.getByRole('button', { name: 'Aceptar (1)' }).click()
    await expect(page.getByRole('status').filter({ hasText: 'agregadas al backlog' })).toBeVisible()

    // 4. La historia aceptada aparece en el backlog
    await expect(page.getByRole('button', { name: `Ver detalle de historia: ${titulo}` })).toBeVisible()
  })
})
