import { useEffect, useState } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { useNavigate, useParams } from 'react-router-dom'
import { z } from 'zod'
import { extraerMensajeError } from '../api/cliente'
import type { RolProyecto } from '../api/tipos'
import GuardRol from '../components/auth/GuardRol'
import Badge from '../components/ui/Badge'
import Button from '../components/ui/Button'
import Card from '../components/ui/Card'
import Input from '../components/ui/Input'
import Modal from '../components/ui/Modal'
import Spinner from '../components/ui/Spinner'
import {
  useActualizarProyecto,
  useAgregarMiembro,
  useCambiarRolMiembro,
  useEliminarProyecto,
  useProyecto,
  useQuitarMiembro,
} from '../hooks/useProyectos'
import { iniciales } from '../lib/formato'
import { puede } from '../lib/permisos'
import { useProyectoStore } from '../store/proyectoStore'
import { useToastStore } from '../store/toastStore'

const esquemaDatos = z.object({
  nombre: z.string().trim().min(2, 'El nombre debe tener al menos 2 caracteres'),
  descripcion: z.string().trim().optional(),
})

const esquemaMiembro = z.object({
  email: z.string().trim().min(1, 'El correo es obligatorio').email('Ingresa un correo válido'),
  rol: z.enum(['ProductOwner', 'ScrumMaster', 'Desarrollador']),
})

type DatosProyecto = z.infer<typeof esquemaDatos>
type DatosMiembro = z.infer<typeof esquemaMiembro>

const ROLES: { valor: RolProyecto; etiqueta: string }[] = [
  { valor: 'ProductOwner', etiqueta: 'Product Owner' },
  { valor: 'ScrumMaster', etiqueta: 'Scrum Master' },
  { valor: 'Desarrollador', etiqueta: 'Desarrollador' },
]

/**
 * Ruta: /proyectos/:id/configuracion · PO
 * Datos del proyecto y gestión de miembros y roles.
 * Responsable: Eliana (Módulo B). Diseño de referencia en Figma.
 */
export default function ConfiguracionPage() {
  const { id = '' } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const rolActual = useProyectoStore((state) => state.rolActual)
  const limpiarProyecto = useProyectoStore((state) => state.limpiarProyecto)
  const mostrarToast = useToastStore((state) => state.mostrarToast)

  const esPo = puede(rolActual, 'gestionarMiembros')

  const { data: proyecto, isPending, isError, refetch } = useProyecto(id)
  const actualizarProyecto = useActualizarProyecto(id)
  const eliminarProyecto = useEliminarProyecto()
  const agregarMiembro = useAgregarMiembro(id)
  const cambiarRol = useCambiarRolMiembro(id)
  const quitarMiembro = useQuitarMiembro(id)

  const [confirmarEliminar, setConfirmarEliminar] = useState(false)
  const [errorAccion, setErrorAccion] = useState<string | null>(null)

  const formDatos = useForm<DatosProyecto>({
    resolver: zodResolver(esquemaDatos),
    defaultValues: { nombre: '', descripcion: '' },
  })

  const formMiembro = useForm<DatosMiembro>({
    resolver: zodResolver(esquemaMiembro),
    defaultValues: { email: '', rol: 'Desarrollador' },
  })

  useEffect(() => {
    if (proyecto) {
      formDatos.reset({
        nombre: proyecto.nombre,
        descripcion: proyecto.descripcion ?? '',
      })
    }
  }, [proyecto, formDatos])

  async function guardarDatos(datos: DatosProyecto) {
    setErrorAccion(null)
    try {
      await actualizarProyecto.mutateAsync({
        nombre: datos.nombre,
        descripcion: datos.descripcion || undefined,
      })
      mostrarToast('Datos del proyecto actualizados', 'exito')
    } catch (error) {
      setErrorAccion(extraerMensajeError(error))
    }
  }

  async function manejarAgregarMiembro(datos: DatosMiembro) {
    setErrorAccion(null)
    try {
      await agregarMiembro.mutateAsync({ email: datos.email, rol: datos.rol })
      mostrarToast('Miembro agregado al proyecto', 'exito')
      formMiembro.reset({ email: '', rol: 'Desarrollador' })
    } catch (error) {
      setErrorAccion(extraerMensajeError(error))
    }
  }

  async function manejarCambiarRol(usuarioId: string, rol: RolProyecto) {
    setErrorAccion(null)
    try {
      await cambiarRol.mutateAsync({ usuarioId, rol })
      mostrarToast('Rol actualizado', 'exito')
    } catch (error) {
      setErrorAccion(extraerMensajeError(error))
    }
  }

  async function manejarQuitarMiembro(usuarioId: string) {
    setErrorAccion(null)
    try {
      await quitarMiembro.mutateAsync(usuarioId)
      mostrarToast('Miembro eliminado del proyecto', 'exito')
    } catch (error) {
      setErrorAccion(extraerMensajeError(error))
    }
  }

  async function confirmarEliminacion() {
    try {
      await eliminarProyecto.mutateAsync(id)
      limpiarProyecto()
      mostrarToast('Proyecto eliminado', 'exito')
      navigate('/proyectos', { replace: true })
    } catch (error) {
      setErrorAccion(extraerMensajeError(error))
      setConfirmarEliminar(false)
    }
  }

  if (isPending) {
    return (
      <Card className="flex flex-col items-center justify-center gap-3 py-12">
        <Spinner tamano={28} etiqueta="Cargando configuración" />
        <p className="text-sm text-slate-600">Cargando configuración del proyecto...</p>
      </Card>
    )
  }

  if (isError || !proyecto) {
    return (
      <Card className="flex flex-col items-center justify-center gap-4 py-10 text-center">
        <p role="alert" className="text-sm font-medium text-peligro">
          No se pudo cargar la configuración del proyecto.
        </p>
        <Button variante="secundario" onClick={() => void refetch()}>
          Reintentar
        </Button>
      </Card>
    )
  }

  return (
    <div className="mx-auto flex max-w-4xl flex-col gap-6">
      <div className="flex items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Configuración del proyecto</h1>
          <p className="text-sm text-slate-600">
            Administra los datos generales y los miembros del equipo.
          </p>
        </div>

        <GuardRol accion="gestionarMiembros">
          <Button variante="peligro" onClick={() => setConfirmarEliminar(true)}>
            Eliminar proyecto
          </Button>
        </GuardRol>
      </div>

      {errorAccion && (
        <p
          role="alert"
          className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-peligro"
        >
          {errorAccion}
        </p>
      )}

      {!esPo && (
        <p
          role="status"
          className="rounded-lg border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900"
        >
          Solo el Product Owner puede editar el proyecto o gestionar miembros.
        </p>
      )}

      <Card titulo="Datos generales">
        <form
          onSubmit={formDatos.handleSubmit(guardarDatos)}
          className="flex flex-col gap-4"
          noValidate
        >
          <Input
            label="Nombre del proyecto"
            disabled={!esPo}
            error={formDatos.formState.errors.nombre?.message}
            {...formDatos.register('nombre')}
          />

          <div className="flex flex-col gap-1">
            <label htmlFor="config-descripcion" className="text-sm font-medium text-slate-700">
              Descripción
            </label>
            <textarea
              id="config-descripcion"
              rows={3}
              disabled={!esPo}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30 disabled:cursor-not-allowed disabled:bg-slate-100"
              {...formDatos.register('descripcion')}
            />
          </div>

          <GuardRol accion="gestionarMiembros">
            <div className="flex justify-end">
              <Button type="submit" cargando={actualizarProyecto.isPending}>
                Guardar cambios
              </Button>
            </div>
          </GuardRol>
        </form>
      </Card>

      <Card titulo="Miembros del equipo">
        {proyecto.miembros.length === 0 ? (
          <p className="text-sm text-slate-600">Este proyecto aún no tiene miembros.</p>
        ) : (
          <ul className="divide-y divide-slate-200">
            {proyecto.miembros.map((miembro) => (
              <li
                key={miembro.usuarioId}
                className="flex flex-wrap items-center justify-between gap-4 py-3"
              >
                <div className="flex items-center gap-3">
                  <span className="flex h-9 w-9 items-center justify-center rounded-full bg-primario-suave text-xs font-semibold text-primario-oscuro">
                    {iniciales(miembro.nombre)}
                  </span>
                  <div>
                    <p className="text-sm font-medium text-slate-900">{miembro.nombre}</p>
                    <p className="text-xs text-slate-500">{miembro.email}</p>
                  </div>
                </div>

                <div className="flex items-center gap-3">
                  {esPo ? (
                    <>
                      <select
                        aria-label={`Rol de ${miembro.nombre}`}
                        value={miembro.rol}
                        onChange={(evento) =>
                          void manejarCambiarRol(
                            miembro.usuarioId,
                            evento.target.value as RolProyecto,
                          )
                        }
                        className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm text-slate-900 focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
                      >
                        {ROLES.map((r) => (
                          <option key={r.valor} value={r.valor}>
                            {r.etiqueta}
                          </option>
                        ))}
                      </select>
                      <Button
                        variante="texto"
                        onClick={() => void manejarQuitarMiembro(miembro.usuarioId)}
                      >
                        Quitar
                      </Button>
                    </>
                  ) : (
                    <Badge
                      texto={ROLES.find((r) => r.valor === miembro.rol)?.etiqueta ?? miembro.rol}
                      color="gris"
                    />
                  )}
                </div>
              </li>
            ))}
          </ul>
        )}

        <GuardRol accion="gestionarMiembros">
          <form
            onSubmit={formMiembro.handleSubmit(manejarAgregarMiembro)}
            className="mt-6 flex flex-wrap items-end gap-3 border-t border-slate-200 pt-4"
            noValidate
          >
            <div className="min-w-[220px] flex-1">
              <Input
                label="Agregar miembro por correo"
                type="email"
                placeholder="compa@scrummate.local"
                error={formMiembro.formState.errors.email?.message}
                {...formMiembro.register('email')}
              />
            </div>

            <div className="flex flex-col gap-1">
              <label htmlFor="nuevo-miembro-rol" className="text-sm font-medium text-slate-700">
                Rol
              </label>
              <select
                id="nuevo-miembro-rol"
                className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus:border-primario focus:outline-none focus:ring-2 focus:ring-primario/30"
                {...formMiembro.register('rol')}
              >
                {ROLES.map((r) => (
                  <option key={r.valor} value={r.valor}>
                    {r.etiqueta}
                  </option>
                ))}
              </select>
            </div>

            <Button type="submit" cargando={agregarMiembro.isPending}>
              Agregar miembro
            </Button>
          </form>
        </GuardRol>
      </Card>

      <Modal
        abierto={confirmarEliminar}
        titulo="Eliminar proyecto"
        onCerrar={() => setConfirmarEliminar(false)}
      >
        <p className="text-sm text-slate-600">
          ¿Seguro que deseas eliminar <strong>{proyecto.nombre}</strong>? Esta acción no se puede
          deshacer.
        </p>
        <div className="mt-6 flex justify-end gap-2">
          <Button variante="secundario" onClick={() => setConfirmarEliminar(false)}>
            Cancelar
          </Button>
          <Button
            variante="peligro"
            cargando={eliminarProyecto.isPending}
            onClick={() => void confirmarEliminacion()}
          >
            Confirmar eliminación
          </Button>
        </div>
      </Modal>
    </div>
  )
}
