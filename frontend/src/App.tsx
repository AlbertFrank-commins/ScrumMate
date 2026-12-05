import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import Toast from './components/ui/Toast'
import AppRouter from './routes/AppRouter'
import { useToastStore } from './store/toastStore'

const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: 1, refetchOnWindowFocus: false } },
})

function ContenedorToasts() {
  const toasts = useToastStore((state) => state.toasts)
  const cerrarToast = useToastStore((state) => state.cerrarToast)

  if (toasts.length === 0) return null

  return (
    <div aria-live="polite" className="fixed bottom-4 right-4 z-50 flex max-w-sm flex-col gap-2">
      {toasts.map((toast) => (
        <Toast
          key={toast.id}
          mensaje={toast.mensaje}
          tipo={toast.tipo}
          onCerrar={() => cerrarToast(toast.id)}
        />
      ))}
    </div>
  )
}

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <AppRouter />
      <ContenedorToasts />
    </QueryClientProvider>
  )
}
