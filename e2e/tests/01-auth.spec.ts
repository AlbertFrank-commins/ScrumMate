import { expect, test } from '@playwright/test'
import { iniciarSesion, registrar, usuarioNuevo } from '../helpers'

test.describe('E2E-01 Registro e inicio de sesión', () => {
  test('registra, cierra sesión, inicia sesión y ve /proyectos', async ({ page }) => {
    const usuario = usuarioNuevo('auth')

    // 1. Registro: al terminar vuelve a /login con el aviso de cuenta creada
    await registrar(page, usuario)
    await expect(page.getByRole('status').filter({ hasText: 'Cuenta creada correctamente' })).toBeVisible()

    // 2. Primer inicio de sesión
    await iniciarSesion(page, usuario)
    await expect(page.getByText(`Sesión iniciada como ${usuario.nombre}`)).toBeVisible()

    // 3. Cerrar sesión
    await page.getByRole('button', { name: 'Cerrar sesión' }).click()
    await expect(page).toHaveURL(/\/login$/)

    // 4. Una ruta protegida ya no es accesible sin sesión
    await page.goto('/proyectos')
    await expect(page).toHaveURL(/\/login/)

    // 5. Volver a entrar con el mismo correo
    await iniciarSesion(page, usuario)
    await expect(page.getByRole('heading', { name: 'Mis proyectos' })).toBeVisible()
  })

  test('muestra un error con una contraseña incorrecta', async ({ page }) => {
    const usuario = usuarioNuevo('auth')
    await registrar(page, usuario)

    await page.getByLabel('Correo electrónico').fill(usuario.email)
    await page.getByLabel('Contraseña').fill('ClaveIncorrecta1')
    await page.getByRole('button', { name: 'Iniciar sesión' }).click()

    await expect(page.getByRole('main').getByRole('alert')).toContainText('Correo o contraseña incorrectos')
    await expect(page).toHaveURL(/\/login$/)
  })
})
