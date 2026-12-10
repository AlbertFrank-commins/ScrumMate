import { expect, type APIRequestContext, type Locator, type Page } from '@playwright/test'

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
export type Rol = 'ProductOwner' | 'ScrumMaster' | 'Desarrollador'

// ---------------------------------------------------------------------------
// Pantallas (lo que hace un usuario)
// ---------------------------------------------------------------------------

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

/** Tarjeta de un proyecto en /proyectos: el bloque más interno con su título y "Abrir proyecto". */
function tarjetaProyecto(page: Page, nombre: string): Locator {
  return page
    .locator('div')
    .filter({ has: page.getByRole('heading', { name: nombre }) })
    .filter({ has: page.getByRole('button', { name: 'Abrir proyecto' }) })
    .last()
}

/** Abre un proyecto existente desde /proyectos. Termina en su backlog. */
export async function abrirProyecto(page: Page, nombre: string) {
  await tarjetaProyecto(page, nombre).getByRole('button', { name: 'Abrir proyecto' }).click()
  await expect(page).toHaveURL(/\/proyectos\/[^/]+\/backlog$/)
}

/** Crea un proyecto desde /proyectos y lo abre. Termina en el backlog del proyecto. */
export async function crearYAbrirProyecto(page: Page, nombre: string) {
  await page.getByRole('button', { name: 'Nuevo proyecto' }).click()
  const modal = page.getByRole('dialog', { name: 'Nuevo proyecto' })
  await modal.getByLabel('Nombre del proyecto').fill(nombre)
  await modal.getByRole('button', { name: 'Crear proyecto' }).click()
  await expect(modal).toBeHidden()
  await abrirProyecto(page, nombre)
}

/** Navega con el menú lateral del proyecto (mantiene el rol elegido al abrir el proyecto). */
export async function irA(page: Page, seccion: 'Backlog' | 'Sprints' | 'Tablero' | 'Reportes' | 'Asistente IA') {
  await page.getByRole('navigation', { name: 'Navegación del proyecto' }).getByRole('link', { name: seccion }).click()
}

/** Arrastra una tarjeta del Kanban hasta una columna (dnd-kit necesita movimientos intermedios). */
export async function arrastrar(page: Page, tarjeta: Locator, columna: Locator) {
  await tarjeta.scrollIntoViewIfNeeded()
  const origen = await tarjeta.boundingBox()
  const destino = await columna.boundingBox()
  if (!origen || !destino) throw new Error('No se encontró la tarjeta o la columna en pantalla')
  const x0 = origen.x + origen.width / 2
  const y0 = origen.y + origen.height / 2
  await page.mouse.move(x0, y0)
  await page.mouse.down()
  await page.mouse.move(x0 + 15, y0 + 5, { steps: 5 })
  await page.mouse.move(destino.x + destino.width / 2, destino.y + 80, { steps: 20 })
  await page.mouse.up()
}

/** Columna del tablero Kanban por estado. */
export function columnaKanban(page: Page, estado: 'PorHacer' | 'EnProgreso' | 'EnRevision' | 'Hecho'): Locator {
  return page.locator(`section[aria-labelledby="columna-${estado}"]`)
}

/** Fecha en formato AAAA-MM-DD sumando días a hoy. */
export function fecha(diasDesdeHoy = 0): string {
  return new Date(Date.now() + diasDesdeHoy * 86_400_000).toISOString().slice(0, 10)
}

// ---------------------------------------------------------------------------
// Datos de prueba por la API (para preparar el escenario rápido)
// ---------------------------------------------------------------------------

const API = '/api/v1'

async function ok<T>(respuesta: Awaited<ReturnType<APIRequestContext['get']>>): Promise<T> {
  if (!respuesta.ok()) {
    throw new Error(`${respuesta.url()} respondió ${respuesta.status()}: ${await respuesta.text()}`)
  }
  const texto = await respuesta.text()
  return (texto ? JSON.parse(texto) : undefined) as T
}

/** Registra un usuario por la API y devuelve su token. */
export async function apiUsuarioConToken(request: APIRequestContext, usuario: Usuario): Promise<string> {
  await ok(await request.post(`${API}/auth/registro`, { data: usuario }))
  const sesion = await ok<{ token: string }>(
    await request.post(`${API}/auth/login`, { data: { email: usuario.email, password: usuario.password } }),
  )
  return sesion.token
}

const auth = (token: string) => ({ Authorization: `Bearer ${token}` })

export async function apiCrearProyecto(request: APIRequestContext, token: string, nombre: string): Promise<string> {
  const r = await ok<{ id: string }>(
    await request.post(`${API}/proyectos`, { headers: auth(token), data: { nombre, descripcion: 'Proyecto de prueba E2E' } }),
  )
  return r.id
}

export async function apiAgregarMiembro(request: APIRequestContext, token: string, proyectoId: string, email: string, rol: Rol) {
  await ok(await request.post(`${API}/proyectos/${proyectoId}/miembros`, { headers: auth(token), data: { proyectoId, email, rol } }))
}

/** Crea una historia y, si se indican, le pone puntos. Devuelve su id. */
export async function apiCrearHistoria(
  request: APIRequestContext,
  token: string,
  proyectoId: string,
  titulo: string,
  puntos?: number,
): Promise<string> {
  const h = await ok<{ id: string }>(
    await request.post(`${API}/proyectos/${proyectoId}/historias`, { headers: auth(token), data: { titulo, prioridad: 'Media' } }),
  )
  if (puntos != null) {
    await ok(await request.patch(`${API}/historias/${h.id}/estimacion`, { headers: auth(token), data: { puntos } }))
  }
  return h.id
}

/** Crea un sprint de dos semanas que empieza hoy (RN-08). Devuelve su id. */
export async function apiCrearSprint(request: APIRequestContext, token: string, proyectoId: string, nombre: string): Promise<string> {
  const r = await ok<string | { id: string }>(
    await request.post(`${API}/proyectos/${proyectoId}/sprints`, {
      headers: auth(token),
      data: { nombre, fechaInicio: fecha(0), fechaFin: fecha(13) },
    }),
  )
  return typeof r === 'string' ? r : r.id
}

export async function apiAgregarAlSprint(request: APIRequestContext, token: string, sprintId: string, historiaId: string) {
  await ok(await request.post(`${API}/sprints/${sprintId}/historias/${historiaId}`, { headers: auth(token) }))
}

export async function apiIniciarSprint(request: APIRequestContext, token: string, sprintId: string) {
  await ok(await request.post(`${API}/sprints/${sprintId}/iniciar`, { headers: auth(token) }))
}

/** Estado del asistente de IA (si Ollama responde y el modelo está descargado). */
export async function apiEstadoIa(request: APIRequestContext, token: string): Promise<{ disponible: boolean; mensaje: string }> {
  return ok(await request.get(`${API}/ia/estado`, { headers: auth(token) }))
}
