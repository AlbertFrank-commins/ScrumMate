import '@testing-library/jest-dom/vitest'
import { server } from '../mocks/server'

if (
  typeof window !== 'undefined' &&
  (!window.localStorage || typeof window.localStorage.getItem !== 'function')
) {
  const datos = new Map<string, string>()
  const storageMock: Storage = {
    get length() {
      return datos.size
    },
    clear: () => datos.clear(),
    getItem: (key) => datos.get(key) ?? null,
    key: (index) => Array.from(datos.keys())[index] ?? null,
    removeItem: (key) => {
      datos.delete(key)
    },
    setItem: (key, value) => {
      datos.set(key, String(value))
    },
  }
  Object.defineProperty(window, 'localStorage', { value: storageMock, configurable: true })
  Object.defineProperty(globalThis, 'localStorage', { value: storageMock, configurable: true })
}

// jsdom no tiene ResizeObserver; ResponsiveContainer de Recharts lo necesita.
if (typeof globalThis.ResizeObserver === 'undefined') {
  globalThis.ResizeObserver = class {
    observe() {}
    unobserve() {}
    disconnect() {}
  }
}

// jsdom reemplaza AbortController, pero el fetch de Node solo acepta su propio AbortSignal.
// Solo en pruebas: se quita el signal para que fetch (p. ej. el chat SSE) funcione con MSW.
// Se instala después de server.listen() para envolver el fetch que intercepta MSW.
let fetchSinEnvolver: typeof fetch | undefined

beforeAll(() => {
  server.listen({ onUnhandledRequest: 'warn' })
  const fetchMsw = globalThis.fetch
  fetchSinEnvolver = fetchMsw
  globalThis.fetch = (entrada: RequestInfo | URL, opciones?: RequestInit) => {
    return fetchMsw(entrada, opciones?.signal ? { ...opciones, signal: null } : opciones)
  }
})
afterEach(() => server.resetHandlers())
afterAll(() => {
  if (fetchSinEnvolver) globalThis.fetch = fetchSinEnvolver
  server.close()
})
