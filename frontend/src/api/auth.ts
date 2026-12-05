import { cliente } from './cliente'
import type { Sesion, Usuario } from './tipos'

/** POST /auth/login */
export async function login(email: string, password: string): Promise<Sesion> {
  const { data } = await cliente.post<Sesion>('/auth/login', { email, password })
  return data
}

/** POST /auth/registro */
export async function registrar(nombre: string, email: string, password: string): Promise<Usuario> {
  const { data } = await cliente.post<Usuario>('/auth/registro', { nombre, email, password })
  return data
}

/** GET /auth/yo */
export async function obtenerYo(): Promise<Usuario> {
  const { data } = await cliente.get<Usuario>('/auth/yo')
  return data
}
