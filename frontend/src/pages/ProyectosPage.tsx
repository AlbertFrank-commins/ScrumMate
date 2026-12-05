import { useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { z } from 'zod'
import { extraerMensajeError } from '../api/cliente'
import type { ProyectoResumen, RolProyecto } from '../api/tipos'
import Badge from '../components/ui/Badge'
import Button from '../components/ui/Button'
import Card from '../components/ui/Card'
import Input from '../components/ui/Input'
import Modal from '../components/ui/Modal'
import Spinner from '../components/ui/Spinner'
import { useCrearProyecto, useProyectos } from '../hooks/useProyectos'
import { useProyectoStore } from '../store/proyectoStore'
import { useSesionStore } from '../store/sesionStore'
import { useToastStore } from '../store/toastStore'

const esquemaProyecto = z.object({
  nombre: z.string().trim().min(2, 'El nombre debe tener al menos 2 caracteres'),
  descripcion: z.string().trim().optional(),
})

type DatosProyecto = z.infer<typeof esquemaProyecto>

const ETIQUETAS_ROL: Record<RolProyecto, string> = {
  ProductOwner: 'Product Owner',
  ScrumMaster: 'Scrum Master',
  Desarrollador: 'Desarrollador',
}

/**
 * Ruta: /proyectos · Autenticado
 * Tarjetas de proyectos con rol, sprint activo y progreso; botón Nuevo proyecto.
 * Responsable: Eliana (Módulo B). Diseño de referencia en Figma.
 */
export default function ProyectosPage() {
  const navigate = useNavigate()
  const usuario = useSesionStore((state) => state.usuario)
  const cerrarSesion = useSesionStore((state) => state.cerrarSesion)
  const seleccionarProyecto = useProyectoStore((state) => state.seleccionarProyecto)
  const limpiarProyecto = useProyectoStore((state) => state.limpiarProyecto)
  const mostrarToast = useToastStore((state) => state.mostrarToast)

  const { data: proyectos, isPending, isError, refetch } = useProyectos()
  const crearProyecto = useCrearProyecto()

  const [modalAbierto, setModalAbierto] = useState(false)
  const [errorModal, setErrorModal] = useState<string | null>(null)

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<DatosProyecto>({
    resolver: zodResolver(esquemaProyecto),
    defaultValues: { nombre: '', descripcion: '' },
  })

  function abrirProyecto(proyecto: ProyectoResumen) {
    seleccionarProyecto(proyecto.id, proyecto.miRol)
    navigate(`/proyectos/${proyecto.id}/backlog`)
  }

  function manejarCerrarSesion() {
    cerrarSesion()
    limpiarProyecto()
    navigate('/login', { replace: true })
  }

  function cerrarModal() {
    setModalAbierto(false)
    setErrorModal(null)
    reset()
  }

  async function onSubmit(datos: DatosProyecto) {
    setErrorModal(null)
    try {
      await crearProyecto.mutateAsync({
        nombre: datos.nombre,
        descripcion: datos.descripcion || undefined,
      })
      mostrarToast('Proyecto creado correctamente', 'exito')
      cerrarModal()
    } catch (error) {
      setErrorModal(extraerMensajeError(error))
    }
  }

  return (
    <div className="min-h-screen bg-fondo">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center justify-between gap-4 px-6 py-4">
          <div>
            <h1 className="text-2xl font-bold text-slate-900">ScrumMate</h1>
            {usuario && (
              <p className="text-sm text-slate-600">Sesión iniciada como {usuario.nombre}</p>
            )}
          </div>
          <div className="flex items-center gap-3">
            <Button onClick={() => setModalAbierto(true)}>Nuevo proyecto</Button>
            <Button variante="secundario" onClick={manejarCerrarSesion}>
              Cerrar sesión
            </Button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-6xl px-6 py-8">
        <div className="mb-6 flex items-center justify-between">
          <h2 className="text-xl font-semibold text-slate-900">Mis proyectos</h2>
        </div>

        {isPending && (
          <Card className="flex flex-col items-center justify-center gap-3 py-12">
            <Spinner tamano={28} etiqueta="Cargando proyectos" />
            <p className="text-sm text-slate-600">Cargando proyectos...</p>
          </Card>
        )}

        {isError && (
          <Card className="flex flex-col items-center justify-center gap-4 py-10 text-center">
            <p role="alert" className="text-sm font-medium text-peligro">
              No se pudieron cargar los proyectos.
            </p>
            <Button variante="secundario" onClick={() => void refetch()}>
              Reintentar
            </Button>
          </Card>
        )}

        {!isPending && !isError && proyectos && proyectos.length === 0 && (
          <Card className="flex flex-col items-center justify-center gap-4 py-12 text-center">
            <p className="text-base font-semibold text-slate-900">Aún no tienes proyectos</p>
            <p className="text-sm text-slate-600">
              Crea tu primer proyecto Scrum para empezar a gestionar el backlog y los sprints.
            </p>
            <Button onClick={() => setModalAbierto(true)}>Crear primer proyecto</Button>
          </Card>
        )}

        {!isPending && !isError && proyectos && proyectos.length > 0 && (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {proyectos.map((proyecto) => (
              <Card key={proyecto.id} className="flex flex-col justify-between gap-4">
                <div>
                  <div className="flex items-start justify-between gap-2">
                    <h3 className="text-base font-semibold text-slate-900">{proyecto.nombre}</h3>
                    <Badge texto={ETIQUETAS_ROL[proyecto.miRol]} color="primario" />
                  </div>
                  <p className="mt-2 text-sm text-slate-600">
                    {proyecto.descripcion || 'Sin descripción'}
                  </p>
                </div>

                <div className="flex items-center justify-between border-t border-slate-100 pt-4">
                  <span className="text-xs font-medium text-slate-500">
                    {proyecto.cantidadMiembros}{' '}
                    {proyecto.cantidadMiembros === 1 ? 'miembro' : 'miembros'}
                  </span>
                  <Button variante="texto" onClick={() => abrirProyecto(proyecto)}>
                    Abrir proyecto
                  </Button>
                </div>
              </Card>
            ))}
          </div>
        )}
      </main>

      <Modal abierto={modalAbierto} titulo="Nuevo proyecto" onCerrar={cerrarModal}>
        <form onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4" noValidate>
          {errorModal && (
            <p
              role="alert"
              className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-peligro"
            >
              {errorModal}
            </p>
          )}

          <Input
            label="Nombre del proyecto"
            placeholder="Ej. ScrumMate"
            error={errors.nombre?.message}
            {...register('nombre')}
          />

          <div className="flex flex-col gap-1">
            <label htmlFor="proyecto-descripcion" className="text-sm font-medium text-slate-700">
              Descripción (opcional)
            </label>
            <textarea
              id="proyecto-descripcion"
              rows={3}
              placeholder="Objetivo general del producto..."
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
              {...register('descripcion')}
            />
          </div>

          <div className="mt-2 flex justify-end gap-2">
            <Button variante="secundario" onClick={cerrarModal}>
              Cancelar
            </Button>
            <Button type="submit" cargando={isSubmitting || crearProyecto.isPending}>
              Crear proyecto
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  )
}
