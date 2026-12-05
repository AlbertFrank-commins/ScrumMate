import { Link } from 'react-router-dom'
import Card from '../components/ui/Card'

/**
 * Ruta: * · Público
 * Página 404 con enlace a /proyectos.
 * Responsable: Eliana (Módulo B). Diseño de referencia en Figma.
 */
export default function NoEncontradoPage() {
  return (
    <main className="flex min-h-screen items-center justify-center bg-fondo px-4 py-12">
      <Card className="w-full max-w-md text-center">
        <p className="text-sm font-semibold text-primario">Error 404</p>
        <h1 className="mt-2 text-2xl font-bold text-slate-900">Página no encontrada</h1>
        <p className="mt-2 text-sm text-slate-600">La ruta que buscas no existe o fue movida.</p>
        <Link
          to="/proyectos"
          className="mt-6 inline-flex items-center justify-center rounded-lg bg-primario px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-primario-oscuro focus:outline-none focus:ring-2 focus:ring-primario focus:ring-offset-2"
        >
          Volver a proyectos
        </Link>
      </Card>
    </main>
  )
}
