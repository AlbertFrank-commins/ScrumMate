import { expect, type Page } from '@playwright/test'

/** Datos de un usuario de prueba con un correo único, para que cada prueba sea independiente. */
export function usuarioNuevo(prefijo = 'e2e') {
  const id = `${Date.now()}${Math.floor(Math.random() * 1000)}`
  return {
    nombre: `Usuario ${prefijo} ${id.slice(-4)}`,
    email: `${prefijo}.${id}@scrummate.test`,
    password: 'Clave12345',
  }
}

export type Usuario = ReturnType<typeof usuarioNuevo>

/** Registra un usuario desde la pantalla /registro. Termina en /login. */
export async function registrar(page: Page, usuario: Usuario) {
  await page.goto('/registro')
  await page.getByLabel('Nombre completo').fill(usuario.nombre)
  await page.getByLabel('Correo electrónico').fill(usuario.email)
  await page.getByLabel('Contraseña', { exact: true }).fill(usuario.password)
  await page.getByLabel('Confirmar contraseña').fill(usuario.password)
  await page.getByRole('button', { name: 'Crear cuenta' }).click()
  await expect(page).toHaveURL(/\/login$/)
}

/** Inicia sesión desde /login. Termina en /proyectos. */
export async function iniciarSesion(page: Page, usuario: Usuario) {
  await page.goto('/login')
  await page.getByLabel('Correo electrónico').fill(usuario.email)
  await page.getByLabel('Contraseña').fill(usuario.password)
  await page.getByRole('button', { name: 'Iniciar sesión' }).click()
  await expect(page).toHaveURL(/\/proyectos$/)
}

/** Crea un proyecto desde /proyectos y lo abre. Termina en el backlog del proyecto. */
export async function crearYAbrirProyecto(page: Page, nombre: string) {
  await page.getByRole('button', { name: 'Nuevo proyecto' }).click()
  const modal = page.getByRole('dialog', { name: 'Nuevo proyecto' })
  await modal.getByLabel('Nombre del proyecto').fill(nombre)
  await modal.getByRole('button', { name: 'Crear proyecto' }).click()
  await expect(modal).toBeHidden()

  // La tarjeta del proyecto es el bloque más interno que tiene su título y el botón "Abrir proyecto"
  const tarjeta = page
    .locator('div')
    .filter({ has: page.getByRole('heading', { name: nombre }) })
    .filter({ has: page.getByRole('button', { name: 'Abrir proyecto' }) })
    .last()
  await tarjeta.getByRole('button', { name: 'Abrir proyecto' }).click()
  await expect(page).toHaveURL(/\/proyectos\/[^/]+\/backlog$/)
}
