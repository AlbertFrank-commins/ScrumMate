import { create } from 'zustand'
import { createJSONStorage, persist, type StateStorage } from 'zustand/middleware'
import type { Usuario } from '../api/tipos'

interface SesionState {
  token: string | null
  usuario: Usuario | null
  iniciarSesion: (token: string, usuario: Usuario) => void
  cerrarSesion: () => void
}

const almacenamientoMemoria: StateStorage = {
  getItem: () => null,
  setItem: () => {},
  removeItem: () => {},
}

function obtenerStorage(): StateStorage {
  if (
    typeof window !== 'undefined' &&
    window.localStorage &&
    typeof window.localStorage.getItem === 'function'
  ) {
    return window.localStorage
  }
  return almacenamientoMemoria
}

export const useSesionStore = create<SesionState>()(
  persist(
    (set) => ({
      token: null,
      usuario: null,
      iniciarSesion: (token, usuario) => set({ token, usuario }),
      cerrarSesion: () => set({ token: null, usuario: null }),
    }),
    {
      name: 'scrummate-sesion',
      storage: createJSONStorage(obtenerStorage),
      partialize: (state) => ({ token: state.token, usuario: state.usuario }),
    },
  ),
)
